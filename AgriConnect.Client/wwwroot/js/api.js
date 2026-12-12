// used by all pages
const Api = {
    tokenKey: 'agri_token',
    userKey: 'agri_user',

    dashboards: {
        Farmer: '/farmer.html',
        Supplier: '/supplier.html',
        Officer: '/officer.html',
        Admin: '/admin.html'
    },

    get token() { return localStorage.getItem(this.tokenKey); },

    get user() {
        try { return JSON.parse(localStorage.getItem(this.userKey)); }
        catch { return null; }
    },

    saveSession(auth) {
        localStorage.setItem(this.tokenKey, auth.token);
        localStorage.setItem(this.userKey, JSON.stringify(auth));
    },

    logout() {
        localStorage.removeItem(this.tokenKey);
        localStorage.removeItem(this.userKey);
        window.location.href = '/login.html';
    },

    requireRole(role) {
        const user = this.user;
        if (!this.token || !user || user.role !== role) {
            this.logout();
            return null;
        }
        document.getElementById('who').textContent = user.username + ' (' + user.role + ')';
        return user;
    },

    // /api/supplier/... -> SupplierApi etc.
    serviceFor(url) {
        const name = url.split("/")[2];
        return { farmer: "Farmer", marketplace: "Farmer", supplier: "Supplier", officer: "Officer", recommendations: "Officer", admin: "Admin" }[name];
    },

    // service is only given for login/register (same url on every API)
    async request(method, url, body, service) {
        service = service || this.serviceFor(url);
        // FormData for the photo upload, json for the rest
        const isFile = body instanceof FormData;
        const headers = isFile ? {} : { 'Content-Type': 'application/json' };
        if (this.token) headers['Authorization'] = 'Bearer ' + this.token;

        const response = await fetch(SERVICES[service] + url, {
            method,
            headers,
            body: isFile ? body : (body ? JSON.stringify(body) : undefined)
        }).catch(() => { throw new Error(service + " service is not running."); });

        if (response.status === 401 && this.token) {
            this.logout();
            throw new Error('Session expired. Please log in again.');
        }
        if (response.status === 403)
            throw new Error('You do not have permission to do that.');
        if (response.status === 204) return null;

        let data = null;
        try { data = await response.json(); } catch { /* no body */ }

        if (!response.ok) {
            const validation = data && data.errors ? Object.values(data.errors).flat().join(' ') : null;
            throw new Error((data && data.message) || validation || 'Request failed (' + response.status + ').');
        }
        return data;
    },

    get(url) { return this.request('GET', url); },
    post(url, body) { return this.request('POST', url, body || {}); },
    put(url, body) { return this.request('PUT', url, body); },
    patch(url, body) { return this.request('PATCH', url, body || {}); },
    del(url) { return this.request('DELETE', url); },

    upload(url, file) {
        const form = new FormData();
        form.append('image', file);
        return this.request('POST', url, form);
    }
};

const esc = (v) => String(v ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const fmtDate = (d) => d ? new Date(d).toLocaleDateString() : '-';
const fmtMoney = (n) => 'Rs. ' + Number(n || 0).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const badge = (s) => '<span class="badge ' + esc(s) + '">' + esc(s) + '</span>';
const $ = (id) => document.getElementById(id);

function showMsg(text, ok) {
    const el = $('msg');
    el.textContent = text;
    el.className = 'msg ' + (ok ? 'ok' : 'err');
    window.scrollTo({ top: 0, behavior: 'smooth' });
    setTimeout(() => { el.className = 'msg'; }, 5000);
}

async function run(action, successText) {
    try {
        await action();
        if (successText) showMsg(successText, true);
    } catch (e) {
        showMsg(e.message, false);
    }
}

function initTabs(onChange) {
    document.querySelectorAll('.tab').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.tab').forEach(b => b.classList.remove('active'));
            document.querySelectorAll('.panel').forEach(p => p.classList.add('hidden'));
            btn.classList.add('active');
            $(btn.dataset.panel).classList.remove('hidden');
            onChange(btn.dataset.panel);
        });
    });
}

// reload every 30s, skipped if the tab is hidden or isBusy() is true
function autoRefresh(action, isBusy) {
    setInterval(async () => {
        if (document.hidden || isBusy()) return;
        try { await action(); } catch { /* try again next time */ }
    }, 30000);
}

function table(headers, rows, emptyText) {
    if (!rows.length) return '<div class="empty">' + esc(emptyText || 'Nothing to show yet.') + '</div>';
    return '<div class="table-wrap"><table><thead><tr>' + headers.map(h => '<th>' + h + '</th>').join('') +
        '</tr></thead><tbody>' + rows.map(r => '<tr>' + r.map(c => '<td>' + c + '</td>').join('') + '</tr>').join('') +
        '</tbody></table></div>';
}

const REGIONS = ['Western', 'Central', 'Southern', 'Northern', 'Eastern', 'North Western', 'North Central', 'Uva', 'Sabaragamuwa'];

function fillRegions(id) {
    $(id).innerHTML = REGIONS.map(r => '<option>' + r + '</option>').join('');
}

// photos are served by FarmerApi. cls is an extra class like "thumb"
function cropImage(c, cls) {
    cls = cls || '';
    return c.imageUrl
        ? '<img class="' + cls + '" src="' + SERVICES.Farmer + esc(c.imageUrl) + '" alt="' + esc(c.cropName) + '">'
        : '<div class="no-img ' + cls + '">No photo</div>';
}

// home page + marketplace tabs
async function loadMarket() {
    const crops = await Api.get('/api/marketplace/crops');
    $('marketList').innerHTML = crops.length ? '<div class="crop-grid">' + crops.map(c =>
        '<div class="crop-card">' + cropImage(c) +
        '<div class="crop-body">' +
        '<div class="item-head"><b>' + esc(c.cropName) + '</b><span class="price">' + fmtMoney(c.pricePerKg) + ' per kg</span></div>' +
        '<div class="meta">' + c.quantityKg + ' kg available in ' + esc(c.location) + '</div>' +
        '<div class="meta">Farmer ' + esc(c.farmerName) + (c.farmerRegion ? ', ' + esc(c.farmerRegion) + ' region' : '') + '</div>' +
        '<p class="crop-desc">' + esc(c.description || '') + '</p>' +
        '<a class="btn sm ghost" href="tel:' + esc(c.contactPhone) + '">Call ' + esc(c.contactPhone) + '</a>' +
        '</div></div>').join('') + '</div>'
        : '<div class="empty">No crops are for sale right now.</div>';
}

async function loadAdvice() {
    const advice = await Api.get('/api/recommendations');
    $('adviceList').innerHTML = advice.length ? advice.map(a =>
        '<div class="card"><h3 style="margin-bottom:4px">' + esc(a.title) + '</h3><div class="meta">' + esc(a.region) + ' region, posted by ' +
        esc(a.officerName) + ' on ' + fmtDate(a.createdAt) + '</div><p style="margin:12px 0 0">' + esc(a.content) + '</p></div>').join('')
        : '<div class="card empty">No advice for your region yet.</div>';
}
