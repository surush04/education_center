// Show hero content immediately (before other scripts run)
document.body.classList.add('page-loaded');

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
  if (!mobileMenu || !menuToggle) return;
  mobileMenu.classList.toggle('open', open);
  menuToggle.classList.toggle('open', open);
  navBackdrop?.classList.toggle('visible', open);
  menuToggle.setAttribute('aria-expanded', String(open));
  menuToggle.setAttribute('aria-label', open ? 'Close menu' : 'Open menu');
  mobileMenu.setAttribute('aria-hidden', String(!open));
  navBackdrop?.setAttribute('aria-hidden', String(!open));
  document.body.classList.toggle('menu-open', open);
  document.body.style.overflow = open ? 'hidden' : '';
}

if (menuToggle && mobileMenu) {
  menuToggle.addEventListener('click', (e) => {
    e.preventDefault();
    e.stopPropagation();
    setMenuOpen(!mobileMenu.classList.contains('open'));
  });
}

navBackdrop?.addEventListener('click', () => setMenuOpen(false));

document.querySelectorAll('.mobile-nav a, .mobile-cta').forEach(a => {
  a.addEventListener('click', () => setMenuOpen(false));
});

document.addEventListener('keydown', (e) => {
  if (e.key === 'Escape') setMenuOpen(false);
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
  container?.querySelectorAll('.reveal, .reveal-left, .reveal-right, .reveal-scale, .reveal-up').forEach((el, i) => {
    if (!el.style.transitionDelay && !el.style.getPropertyValue('--i')) {
      el.style.transitionDelay = `${Math.min(i * 0.08, 0.4)}s`;
    }
    revealObserver.observe(el);
  });
}

document.querySelectorAll('.reveal, .reveal-left, .reveal-right, .reveal-scale, .reveal-up').forEach(el => {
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
  const configured = window.APP_CONFIG?.apiUrl?.trim();
  if (configured) return configured.replace(/\/$/, '');

  const { hostname, port, origin, protocol } = window.location;
  const isLocal = hostname === 'localhost' || hostname === '127.0.0.1';
  if (isLocal && port && port !== '5080') {
    return 'http://localhost:5080';
  }
  if (protocol === 'http:' || protocol === 'https:') {
    return origin;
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
  const teacherCarousel = document.getElementById('teacherCarousel');
  const centersList = document.getElementById('centersList');
  if (courseGrid && !courseGrid.children.length) courseGrid.innerHTML = skel;
  if (teacherCarousel && !teacherCarousel.querySelector('.teacher-carousel-shell')) {
    teacherCarousel.innerHTML = '<div class="teacher-carousel-skeleton skeleton-card"></div>';
  }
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

  const isFirstLoad = !document.querySelector('.course-card, .teacher-carousel-shell, #centersList li:not(.skeleton-card)');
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
  const teacherCarousel = document.getElementById('teacherCarousel');
  if (courseGrid && !courseGrid.querySelector('.course-card')) courseGrid.innerHTML = msg;
  if (teacherCarousel && !teacherCarousel.querySelector('.teacher-carousel-shell')) teacherCarousel.innerHTML = msg;
}

const TEACHER_HUES = [42, 38, 45, 40, 35, 48];
let teachersCache = [];
let teacherIndex = 0;
let teacherTransitioning = false;
let teacherCarouselTimer = null;
let teacherPhotoActive = 'A';

function teacherPhotoHtml(t, i) {
  const initial = (t.fullName || '?').trim()[0] || '?';
  if (t.photoUrl) {
    return `<img src="${photoUrl(t.photoUrl)}" alt="${escapeHtml(t.fullName)}" class="teacher-carousel-img" loading="eager" decoding="async" />`;
  }
  return `<div class="teacher-carousel-avatar" style="--hue:${TEACHER_HUES[i % TEACHER_HUES.length]}">${initial}</div>`;
}

function teacherInfoHtml(t) {
  return `
    ${t.centerName ? `<span class="teacher-center-pill">${escapeHtml(t.centerName)}</span>` : ''}
    <h3 class="teacher-carousel-name">${escapeHtml(t.fullName)}</h3>
    ${t.role ? `<p class="teacher-role">${escapeHtml(t.role)}</p>` : ''}
    ${t.experience ? `<p class="teacher-exp"><span class="teacher-exp-icon">✦</span>${escapeHtml(t.experience)}</p>` : ''}
    ${t.bio ? `<p class="teacher-bio">${escapeHtml(t.bio)}</p>` : ''}
  `;
}

function renderTeachers(teachers) {
  const root = document.getElementById('teacherCarousel');
  if (!root || !teachers.length) return;

  stopTeacherAutoplay();
  teachersCache = teachers;
  teacherIndex = 0;
  teacherPhotoActive = 'A';
  teacherTransitioning = false;

  root.innerHTML = `
    <div class="teacher-carousel-shell">
      <div class="teacher-carousel-viewport" id="teacherViewport">
        <div class="teacher-carousel-visual">
          <div class="teacher-carousel-photo is-active" id="teacherPhotoA"></div>
          <div class="teacher-carousel-photo" id="teacherPhotoB"></div>
          <div class="teacher-carousel-frame" aria-hidden="true"></div>
        </div>
        <div class="teacher-carousel-panel">
          <div class="teacher-carousel-info is-active" id="teacherInfoA"></div>
          <div class="teacher-carousel-info" id="teacherInfoB"></div>
        </div>
      </div>
    </div>
    <div class="teacher-carousel-footer">
      <div class="teacher-carousel-toolbar">
        <button type="button" class="teacher-nav teacher-nav--prev" id="teacherPrev" aria-label="Previous">‹</button>
        <div class="teacher-carousel-thumbs-track">
          <div class="teacher-carousel-thumbs" id="teacherThumbs"></div>
        </div>
        <button type="button" class="teacher-nav teacher-nav--next" id="teacherNext" aria-label="Next">›</button>
      </div>
      <div class="teacher-carousel-meta">
        <div class="teacher-carousel-progress" aria-hidden="true"><span id="teacherProgress"></span></div>
        <div class="teacher-carousel-counter" id="teacherCounter"></div>
      </div>
    </div>
  `;

  const thumbs = document.getElementById('teacherThumbs');
  thumbs.innerHTML = teachers.map((t, i) => {
    const initial = (t.fullName || '?').trim()[0] || '?';
    const inner = t.photoUrl
      ? `<img src="${photoUrl(t.photoUrl)}" alt="" loading="lazy" decoding="async" />`
      : `<span class="teacher-thumb-letter">${initial}</span>`;
    return `<button type="button" class="teacher-thumb${i === 0 ? ' active' : ''}" data-index="${i}" aria-label="${escapeHtml(t.fullName)}" aria-current="${i === 0 ? 'true' : 'false'}">${inner}</button>`;
  }).join('');

  setTeacherSlide(0, 0, true);
  bindTeacherCarousel(root);
  observeReveal(root);
}

function getTeacherLayers() {
  return {
    photoA: document.getElementById('teacherPhotoA'),
    photoB: document.getElementById('teacherPhotoB'),
    infoA: document.getElementById('teacherInfoA'),
    infoB: document.getElementById('teacherInfoB')
  };
}

function setTeacherSlide(index, direction, instant) {
  const t = teachersCache[index];
  const { photoA, photoB, infoA, infoB } = getTeacherLayers();
  if (!t || !photoA || !photoB || !infoA || !infoB) return;

  const activePhoto = teacherPhotoActive === 'A' ? photoA : photoB;
  const nextPhoto = teacherPhotoActive === 'A' ? photoB : photoA;
  const activeInfo = teacherPhotoActive === 'A' ? infoA : infoB;
  const nextInfo = teacherPhotoActive === 'A' ? infoB : infoA;

  nextPhoto.innerHTML = teacherPhotoHtml(t, index);
  nextInfo.innerHTML = teacherInfoHtml(t);

  const enterFrom = direction >= 0 ? 'from-right' : 'from-left';
  const leaveTo = direction >= 0 ? 'to-left' : 'to-right';

  if (instant || direction === 0) {
    activePhoto.innerHTML = teacherPhotoHtml(t, index);
    activeInfo.innerHTML = teacherInfoHtml(t);
    [photoA, photoB, infoA, infoB].forEach(el => {
      el.classList.remove('is-active', 'is-leaving', 'is-entering', 'from-right', 'from-left', 'to-left', 'to-right');
    });
    activePhoto.classList.add('is-active');
    activeInfo.classList.add('is-active');
  } else {
    nextPhoto.classList.add('is-entering', enterFrom);
    nextInfo.classList.add('is-entering', enterFrom);
    activePhoto.classList.add('is-leaving', leaveTo);
    activeInfo.classList.add('is-leaving', leaveTo);

    requestAnimationFrame(() => {
      nextPhoto.classList.add('is-active');
      nextInfo.classList.add('is-active');
    });

    setTimeout(() => {
      activePhoto.innerHTML = '';
      activeInfo.innerHTML = '';
      [photoA, photoB, infoA, infoB].forEach(el => {
        el.classList.remove('is-leaving', 'is-entering', 'from-right', 'from-left', 'to-left', 'to-right');
      });
      activePhoto.classList.remove('is-active');
      activeInfo.classList.remove('is-active');
      nextPhoto.classList.add('is-active');
      nextInfo.classList.add('is-active');
      teacherPhotoActive = teacherPhotoActive === 'A' ? 'B' : 'A';
    }, 480);
  }

  teacherIndex = index;
  updateTeacherUI(index);
  preloadTeacherPhotos(index);
}

function preloadTeacherPhotos(index) {
  const len = teachersCache.length;
  if (len <= 1) return;
  [index + 1, index - 1].forEach(offset => {
    const t = teachersCache[(index + offset + len) % len];
    if (t?.photoUrl) {
      const img = new Image();
      img.src = photoUrl(t.photoUrl);
    }
  });
}

function goTeacher(delta) {
  if (teacherTransitioning || teachersCache.length <= 1) return;
  teacherTransitioning = true;
  const next = (teacherIndex + delta + teachersCache.length) % teachersCache.length;
  setTeacherSlide(next, delta);
  resetTeacherAutoplay();
  setTimeout(() => { teacherTransitioning = false; }, 500);
}

function jumpTeacher(index) {
  if (teacherTransitioning || index === teacherIndex || !teachersCache.length) return;
  teacherTransitioning = true;
  setTeacherSlide(index, index > teacherIndex ? 1 : -1);
  resetTeacherAutoplay();
  setTimeout(() => { teacherTransitioning = false; }, 500);
}

function updateTeacherUI(index) {
  document.querySelectorAll('.teacher-thumb').forEach((btn, i) => {
    btn.classList.toggle('active', i === index);
    btn.setAttribute('aria-current', i === index ? 'true' : 'false');
  });
  const total = teachersCache.length;
  const counter = document.getElementById('teacherCounter');
  if (counter) counter.textContent = `${index + 1} / ${total}`;
  const progress = document.getElementById('teacherProgress');
  if (progress && total > 0) {
    progress.style.width = `${((index + 1) / total) * 100}%`;
  }
  scrollTeacherThumbIntoView(index);

  const prev = document.getElementById('teacherPrev');
  const next = document.getElementById('teacherNext');
  const hideNav = total <= 1;
  prev?.toggleAttribute('hidden', hideNav);
  next?.toggleAttribute('hidden', hideNav);
}

function scrollTeacherThumbIntoView(index) {
  const track = document.getElementById('teacherThumbs');
  const btn = track?.querySelector(`.teacher-thumb[data-index="${index}"]`);
  if (!btn || !track) return;
  const trackRect = track.getBoundingClientRect();
  const btnRect = btn.getBoundingClientRect();
  const offset = btnRect.left - trackRect.left - (trackRect.width / 2) + (btnRect.width / 2);
  track.scrollBy({ left: offset, behavior: 'smooth' });
}

function startTeacherAutoplay() {
  stopTeacherAutoplay();
  if (teachersCache.length <= 1) return;
  teacherCarouselTimer = setInterval(() => goTeacher(1), 6000);
}

function stopTeacherAutoplay() {
  if (teacherCarouselTimer) clearInterval(teacherCarouselTimer);
  teacherCarouselTimer = null;
}

function resetTeacherAutoplay() {
  stopTeacherAutoplay();
  startTeacherAutoplay();
}

function bindTeacherCarousel(root) {
  document.getElementById('teacherPrev')?.addEventListener('click', () => goTeacher(-1));
  document.getElementById('teacherNext')?.addEventListener('click', () => goTeacher(1));

  document.getElementById('teacherThumbs')?.addEventListener('click', e => {
    const btn = e.target.closest('.teacher-thumb');
    if (!btn) return;
    const idx = Number(btn.dataset.index);
    if (Number.isNaN(idx)) return;
    jumpTeacher(idx);
  });

  const viewport = document.getElementById('teacherViewport');
  let touchStartX = 0;
  viewport?.addEventListener('touchstart', e => {
    touchStartX = e.changedTouches[0].clientX;
    stopTeacherAutoplay();
  }, { passive: true });
  viewport?.addEventListener('touchend', e => {
    const dx = e.changedTouches[0].clientX - touchStartX;
    if (Math.abs(dx) > 48) goTeacher(dx < 0 ? 1 : -1);
    startTeacherAutoplay();
  }, { passive: true });

  root.addEventListener('mouseenter', stopTeacherAutoplay);
  root.addEventListener('mouseleave', startTeacherAutoplay);
  root.addEventListener('focusin', stopTeacherAutoplay);
  root.addEventListener('focusout', e => {
    if (!root.contains(e.relatedTarget)) startTeacherAutoplay();
  });

  startTeacherAutoplay();
}

function courseMeta(name, i) {
  const n = (name || '').toLowerCase();
  if (n.includes('ielts')) return { icon: '🎯', tag: 'IELTS' };
  if (n.includes('upper')) return { icon: '🏆', tag: 'C1' };
  if (n.includes('pre-intermediate') || n.includes('pre intermediate')) return { icon: '📙', tag: 'A2+' };
  if (n.includes('intermediate')) return { icon: '📗', tag: 'B1' };
  if (n.includes('elementary')) return { icon: '📘', tag: 'A1' };
  if (n.includes('speaking')) return { icon: '🗣️', tag: 'Club' };
  return { icon: '📚', tag: String(i + 1).padStart(2, '0') };
}

function pickFeaturedCourseIndex(courses) {
  const idx = courses.findIndex(c => /intermediate/i.test(c.name || '') && !/pre/i.test(c.name || ''));
  if (idx >= 0) return idx;
  return Math.min(1, courses.length - 1);
}

function renderCourses(courses) {
  const grid = document.getElementById('courseGrid');
  if (!grid || !courses.length) return;
  const featuredIdx = pickFeaturedCourseIndex(courses);

  grid.innerHTML = courses.map((c, i) => {
    const meta = courseMeta(c.name, i);
    const isFeatured = i === featuredIdx;
    return `
    <article class="course-card reveal-up${isFeatured ? ' course-card--featured' : ''}" style="--i: ${i}">
      <div class="course-card-glow" aria-hidden="true"></div>
      <div class="course-card-shine" aria-hidden="true"></div>
      <div class="course-card-top">
        <span class="course-icon">${meta.icon}</span>
        <span class="course-tag">${escapeHtml(meta.tag)}</span>
        <span class="course-num">${String(i + 1).padStart(2, '0')}</span>
      </div>
      <div class="course-card-body">
        <h3>${escapeHtml(c.name)}</h3>
        <p>${escapeHtml(c.description || '')}</p>
        ${(c.duration || c.schedule) ? `<ul>
          ${c.duration ? `<li><span class="course-pill-icon">⏱</span>${escapeHtml(c.duration)}</li>` : ''}
          ${c.schedule ? `<li><span class="course-pill-icon">📅</span>${escapeHtml(c.schedule)}</li>` : ''}
        </ul>` : ''}
      </div>
      <div class="course-foot">
        <a href="#contact" class="course-cta" data-i18n="courses.more">Сабти ном <span aria-hidden="true">→</span></a>
      </div>
    </article>`;
  }).join('');
  if (window.applyI18n) window.applyI18n();
  observeReveal(grid);
}

function renderCenters(centers) {
  const list = document.getElementById('centersList');
  if (!list || !centers.length) return;
  const labels = getCenterStatLabels();
  list.innerHTML = centers.map((c, i) => `
    <li class="center-card reveal-left" style="--i: ${i}">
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
  observeReveal(list);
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
    formNote.classList.add('pop-in');
    form.reset();
    setTimeout(() => {
      formNote.hidden = true;
      formNote.classList.remove('pop-in');
    }, 6000);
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

// Hero + header entrance — run early so content is never stuck hidden
function initPageAnimations() {
  if (document.body.classList.contains('page-loaded')) return;
  document.body.classList.add('page-loaded');
}

initPageAnimations();
document.addEventListener('DOMContentLoaded', initPageAnimations);
window.addEventListener('load', initPageAnimations, { once: true });
