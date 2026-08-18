// Header scroll + progress
const header = document.querySelector('.site-header');
const scrollProgress = document.getElementById('scrollProgress');
const backTop = document.getElementById('backTop');

window.addEventListener('scroll', () => {
  const y = window.scrollY;
  header?.classList.toggle('scrolled', y > 40);
  backTop?.classList.toggle('visible', y > 500);

  const docH = document.documentElement.scrollHeight - window.innerHeight;
  if (scrollProgress && docH > 0) {
    scrollProgress.style.width = `${(y / docH) * 100}%`;
  }
}, { passive: true });

backTop?.addEventListener('click', () => {
  window.scrollTo({ top: 0, behavior: 'smooth' });
});

// Mobile menu
const menuToggle = document.getElementById('menuToggle');
const mobileMenu = document.getElementById('mobileMenu');
const navBackdrop = document.getElementById('navBackdrop');

function setMenuOpen(open) {
  mobileMenu?.classList.toggle('open', open);
  menuToggle?.classList.toggle('open', open);
  navBackdrop?.classList.toggle('visible', open);
  menuToggle?.setAttribute('aria-expanded', String(open));
  mobileMenu?.setAttribute('aria-hidden', String(!open));
  navBackdrop?.setAttribute('aria-hidden', String(!open));
  document.body.style.overflow = open ? 'hidden' : '';
}

menuToggle?.addEventListener('click', () => setMenuOpen(!mobileMenu?.classList.contains('open')));
navBackdrop?.addEventListener('click', () => setMenuOpen(false));

document.querySelectorAll('.mobile-nav a, .mobile-cta').forEach(a => {
  a.addEventListener('click', () => setMenuOpen(false));
});

// Scroll reveal
const revealObserver = new IntersectionObserver(entries => {
  entries.forEach(e => {
    if (e.isIntersecting) {
      e.target.classList.add('visible');
      revealObserver.unobserve(e.target);
    }
  });
}, { threshold: 0.1, rootMargin: '0px 0px -30px 0px' });

function observeReveal(container) {
  container?.querySelectorAll('.reveal, .reveal-left, .reveal-scale, .reveal-up').forEach((el, i) => {
    if (!el.style.transitionDelay && !el.style.getPropertyValue('--i')) {
      el.style.transitionDelay = `${Math.min(i * 0.08, 0.4)}s`;
    }
    revealObserver.observe(el);
  });
}

document.querySelectorAll('.reveal, .reveal-left, .reveal-scale, .reveal-up').forEach(el => {
  revealObserver.observe(el);
});

// Nav active on scroll
const sections = document.querySelectorAll('section[id]');
const navLinks = document.querySelectorAll('.desktop-nav a, .mobile-nav a, .footer-links a');

function updateNavActive() {
  const y = window.scrollY + 120;
  let current = '';
  sections.forEach(sec => {
    if (sec.offsetTop <= y) current = sec.id;
  });
  navLinks.forEach(link => {
    const href = link.getAttribute('href');
    link.classList.toggle('active', href === `#${current}`);
  });
}
window.addEventListener('scroll', updateNavActive, { passive: true });
updateNavActive();

// Parallax orbs
const orbs = document.querySelectorAll('.orb');
if (window.matchMedia('(pointer: fine)').matches) {
  document.addEventListener('mousemove', e => {
    const x = (e.clientX / window.innerWidth - 0.5) * 2;
    const y = (e.clientY / window.innerHeight - 0.5) * 2;
    orbs.forEach((orb, i) => {
      const factor = (i + 1) * 12;
      orb.style.transform = `translate(${x * factor}px, ${y * factor}px)`;
    });
  }, { passive: true });
}

// Contact form + API
const form = document.getElementById('contactForm');
const formNote = document.getElementById('formNote');
const formError = document.getElementById('formError');

function apiBase() {
  if (window.location.protocol === 'http:' || window.location.protocol === 'https:') {
    return window.location.origin;
  }
  return 'http://localhost:5080';
}

const API_URL = () => `${apiBase()}/api/leads`;
const PUBLIC_API = () => `${apiBase()}/api/public/site`;

function currentLang() {
  return localStorage.getItem('site-lang') || document.documentElement.lang || 'tg';
}

function photoUrl(url) {
  if (!url) return '';
  if (url.startsWith('http')) return url;
  if (url.startsWith('/')) return `${apiBase()}${url}`;
  return url;
}

function showSkeleton() {
  const skel = '<div class="skeleton-grid"><div class="skeleton-card"></div><div class="skeleton-card"></div><div class="skeleton-card"></div></div>';
  const courseGrid = document.getElementById('courseGrid');
  const teacherGrid = document.getElementById('teacherGrid');
  const centersList = document.getElementById('centersList');
  if (courseGrid && !courseGrid.children.length) courseGrid.innerHTML = skel;
  if (teacherGrid && !teacherGrid.children.length) teacherGrid.innerHTML = skel;
  if (centersList && !centersList.children.length) {
    centersList.innerHTML = '<li class="skeleton-card" style="height:72px;list-style:none"></li>'.repeat(3);
  }
}

let loadRequestId = 0;
let lastLoadedLang = '';
let isLoadingContent = false;

async function loadSiteContent() {
  const lang = currentLang();
  if (isLoadingContent || (lang === lastLoadedLang && document.querySelector('.course-card'))) return;

  const isFirstLoad = !document.querySelector('.course-card, .teacher-card, #centersList li:not(.skeleton-card)');
  if (isFirstLoad) showSkeleton();

  isLoadingContent = true;
  const requestId = ++loadRequestId;
  try {
    const res = await fetch(`${PUBLIC_API()}?lang=${lang}`);
    if (!res.ok) throw new Error('bad response');
    const data = await res.json();
    if (requestId !== loadRequestId) return;
    lastLoadedLang = lang;
    renderCourses(data.courses || []);
    renderTeachers(data.teachers || []);
    renderCenters(data.centers || []);
    updateStats(data);
  } catch {
    if (requestId === loadRequestId) showLoadError();
  } finally {
    if (requestId === loadRequestId) isLoadingContent = false;
  }
}

function showLoadError() {
  const msg = '<p class="load-error">Маълумот бор нашуд. Сайтро аз <a href="http://localhost:5080">localhost:5080</a> кушоед.</p>';
  const courseGrid = document.getElementById('courseGrid');
  const teacherGrid = document.getElementById('teacherGrid');
  if (courseGrid && !courseGrid.querySelector('.course-card')) courseGrid.innerHTML = msg;
  if (teacherGrid && !teacherGrid.querySelector('.teacher-card')) teacherGrid.innerHTML = msg;
}

function renderCourses(courses) {
  const grid = document.getElementById('courseGrid');
  if (!grid || !courses.length) return;
  grid.innerHTML = courses.map((c, i) => `
    <article class="course-card visible${i === 1 ? ' featured' : ''}">
      <span class="course-num">${String(i + 1).padStart(2, '0')}</span>
      <h3>${escapeHtml(c.name)}</h3>
      <p>${escapeHtml(c.description || '')}</p>
      <ul>
        ${c.duration ? `<li>${escapeHtml(c.duration)}</li>` : ''}
        ${c.schedule ? `<li>${escapeHtml(c.schedule)}</li>` : ''}
      </ul>
      <div class="course-foot">
        <a href="#contact" class="link-arrow" data-i18n="courses.more">Сабти ном →</a>
      </div>
    </article>
  `).join('');
  if (window.applyI18n) window.applyI18n();
}

function renderTeachers(teachers) {
  const grid = document.getElementById('teacherGrid');
  if (!grid || !teachers.length) return;
  const hues = [42, 38, 45, 40, 35, 48];
  grid.innerHTML = teachers.map((t, i) => {
    const initial = (t.fullName || '?').trim()[0] || '?';
    const img = t.photoUrl
      ? `<img src="${photoUrl(t.photoUrl)}" alt="${escapeHtml(t.fullName)}" class="teacher-photo" loading="lazy" />`
      : `<div class="teacher-avatar" style="--hue: ${hues[i % hues.length]}">${initial}</div>`;
    return `
    <article class="teacher-card reveal-up" style="--i: ${i}">
      <div class="teacher-card-shine" aria-hidden="true"></div>
      <div class="teacher-card-inner">
        <div class="teacher-photo-wrap">
          <span class="teacher-photo-ring" aria-hidden="true"></span>
          ${img}
        </div>
        <div class="teacher-info">
          <h3>${escapeHtml(t.fullName)}</h3>
          ${t.centerName ? `<span class="teacher-center-pill">${escapeHtml(t.centerName)}</span>` : ''}
          ${t.role ? `<p class="teacher-role">${escapeHtml(t.role)}</p>` : ''}
          ${t.experience ? `<p class="teacher-exp"><span class="teacher-exp-icon">✦</span>${escapeHtml(t.experience)}</p>` : ''}
          ${t.bio ? `<p class="teacher-bio">${escapeHtml(t.bio)}</p>` : ''}
        </div>
      </div>
    </article>`;
  }).join('');
  observeReveal(grid);
}

function renderCenters(centers) {
  const list = document.getElementById('centersList');
  if (!list || !centers.length) return;
  const labels = getCenterStatLabels();
  list.innerHTML = centers.map(c => `
    <li class="visible center-card">
      <span>📍</span>
      <div>
        <strong>${escapeHtml(c.name)}</strong><br/>
        ${escapeHtml(c.address || '')}
        ${c.workingHours ? `<br/><small>${escapeHtml(c.workingHours)}</small>` : ''}
        ${c.description ? `<br/><small>${escapeHtml(c.description)}</small>` : ''}
        <div class="center-stats">
          <span>${labels.students}: <b>${c.studentCount ?? 0}</b></span>
          <span>${labels.teachers}: <b>${c.teacherCount ?? 0}</b></span>
          <span>${labels.courses}: <b>${c.courseCount ?? 0}</b></span>
        </div>
      </div>
    </li>
  `).join('');
  const main = centers[0];
  if (main) {
    const phone = document.getElementById('mainPhone');
    const email = document.getElementById('mainEmail');
    if (phone && main.phone) { phone.href = `tel:${main.phone.replace(/\s/g, '')}`; phone.textContent = main.phone; }
    if (email && main.email) { email.href = `mailto:${main.email}`; email.textContent = main.email; }
  }
}

function getCenterStatLabels() {
  const lang = currentLang();
  const dict = window.siteI18n?.[lang] || window.siteI18n?.tg || {};
  return {
    students: dict['contact.students'] || 'Донишҷӯ',
    teachers: dict['contact.teachers'] || 'Муаллим',
    courses: dict['contact.courses'] || 'Курс'
  };
}

function updateStats(data) {
  const s = data.stats || {};
  const values = {
    students: s.studentCount != null ? String(s.studentCount) : '—',
    teachers: s.teacherCount != null ? String(s.teacherCount) : '—',
    courses: s.courseCount != null ? String(s.courseCount) : '—',
    satisfaction: s.satisfactionPercent != null ? `${s.satisfactionPercent}%` : null
  };

  document.querySelectorAll('.hero-stats .stat').forEach(stat => {
    const key = stat.dataset.stat;
    const strong = stat.querySelector('strong');
    if (!key || !strong) return;
    if (key === 'satisfaction') {
      stat.hidden = values.satisfaction == null;
      if (values.satisfaction == null) return;
    }
    strong.textContent = values[key] ?? '—';
    delete strong.dataset.animated;
    if (stat.getBoundingClientRect().top < window.innerHeight) {
      strong.dataset.animated = '1';
      animateValue(strong, strong.textContent);
    }
  });
}

function escapeHtml(text) {
  const d = document.createElement('div');
  d.textContent = text;
  return d.innerHTML;
}

document.addEventListener('DOMContentLoaded', loadSiteContent);
document.addEventListener('langchange', e => {
  if (e.detail?.lang && e.detail.lang !== lastLoadedLang) loadSiteContent();
});

form?.addEventListener('submit', async e => {
  e.preventDefault();
  formNote.hidden = true;
  formError.hidden = true;

  const data = new FormData(form);
  const payload = {
    fullName: String(data.get('name') || '').trim(),
    phone: String(data.get('phone') || '').trim(),
    email: String(data.get('email') || '').trim() || undefined,
    message: String(data.get('message') || '').trim() || undefined
  };

  const submitBtn = form.querySelector('[type="submit"]');
  if (submitBtn) submitBtn.disabled = true;

  try {
    const res = await fetch(API_URL(), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    if (!res.ok) throw new Error('failed');
    formNote.hidden = false;
    form.reset();
    setTimeout(() => { formNote.hidden = true; }, 6000);
  } catch {
    formError.hidden = false;
  } finally {
    if (submitBtn) submitBtn.disabled = false;
  }
});

// Counter animation for stats
function animateValue(el, end, duration = 1400) {
  if (!end || end === '—' || Number.isNaN(parseFloat(end))) return;
  const startTime = performance.now();
  const isPercent = String(end).includes('%');
  const hasPlus = String(end).includes('+');
  const numEnd = parseFloat(end);

  function tick(now) {
    const t = Math.min((now - startTime) / duration, 1);
    const eased = 1 - Math.pow(1 - t, 4);
    const val = Math.round(numEnd * eased);
    if (isPercent) el.textContent = val + '%';
    else if (hasPlus) el.textContent = val + '+';
    else el.textContent = String(val);
    if (t < 1) requestAnimationFrame(tick);
    else el.textContent = end;
  }
  requestAnimationFrame(tick);
}

const statObserver = new IntersectionObserver(entries => {
  entries.forEach(e => {
    if (!e.isIntersecting) return;
    const strong = e.target.querySelector('strong');
    if (strong && !strong.dataset.animated) {
      strong.dataset.animated = '1';
      animateValue(strong, strong.textContent);
    }
    statObserver.unobserve(e.target);
  });
}, { threshold: 0.5 });
document.querySelectorAll('.stat').forEach(s => statObserver.observe(s));

// Hero text entrance on load
window.addEventListener('load', () => {
  document.querySelector('.hero-copy')?.classList.add('visible');
  document.querySelector('.hero-visual')?.classList.add('visible');
});
