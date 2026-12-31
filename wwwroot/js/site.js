(() => {
    const form = document.getElementById('generator-controls');
    if (!form) return;

    const localeInput = document.getElementById('locale');
    const seedInput = document.getElementById('seed');
    const likesInput = document.getElementById('likes-average');
    const reviewsInput = document.getElementById('reviews-average');
    const randomSeedButton = document.getElementById('random-seed');
    const tableView = document.getElementById('table-view');
    const galleryView = document.getElementById('gallery-view');
    const tableRows = document.getElementById('movie-rows');
    const gallery = document.getElementById('movie-gallery');
    const sentinel = document.getElementById('gallery-sentinel');
    const pageLabel = document.getElementById('page-label');
    const previousButton = document.getElementById('previous-page');
    const nextButton = document.getElementById('next-page');
    const statusMessage = document.getElementById('status-message');
    const resultSummary = document.getElementById('result-summary');
    const endpoint = document.getElementById('movies-endpoint').dataset.url;
    const initialData = JSON.parse(document.getElementById('initial-movie-page').textContent || 'null');
    const ui = JSON.parse(document.getElementById('ui-strings').textContent || '{}');

    const state = { page: 1, pageSize: 12, mode: 'table', loading: false, observer: null, controller: null };

    function format(template, values) {
        return String(template || '').replace(/\{(\w+)\}/g, (_, key) => values[key] ?? '');
    }

    function makeElement(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    }

    function currentQuery() {
        return {
            locale: localeInput.value,
            seed: seedInput.value.trim(),
            likesAverage: likesInput.value,
            reviewsAverage: reviewsInput.value
        };
    }

    function syncUrl() {
        const url = new URL(window.location.href);
        const query = currentQuery();
        url.searchParams.set('locale', query.locale);
        url.searchParams.set('seed', query.seed);
        url.searchParams.set('likesAverage', query.likesAverage);
        url.searchParams.set('reviewsAverage', query.reviewsAverage);
        window.history.replaceState({}, '', url);
    }

    function makeReviewList(reviews) {
        const list = makeElement('ul', 'review-list');
        if (reviews.length === 0) {
            list.append(makeElement('li', 'review-item', ui.noReviews));
            return list;
        }
        reviews.forEach(review => {
            const item = makeElement('li', 'review-item');
            item.append(makeElement('span', 'review-byline', `${review.author}  ·  ${'★'.repeat(review.rating)}`));
            item.append(document.createTextNode(review.text));
            list.append(item);
        });
        return list;
    }

    function youtubeVideoId(url) {
        if (!url) return null;
        try {
            const parsed = new URL(url, window.location.origin);
            const host = parsed.hostname.replace(/^www\./, '');
            if (host === 'youtu.be') {
                return parsed.pathname.split('/').filter(Boolean)[0] || null;
            }
            if (host === 'youtube.com' || host === 'm.youtube.com' || host === 'youtube-nocookie.com') {
                if (parsed.searchParams.get('v')) return parsed.searchParams.get('v');
                const parts = parsed.pathname.split('/').filter(Boolean);
                if (parts[0] === 'embed' || parts[0] === 'shorts' || parts[0] === 'v') {
                    return parts[1] || null;
                }
            }
        } catch {
            return null;
        }
        return null;
    }

    function makeTrailer(movie) {
        const trailer = movie.trailer;
        const preview = makeElement('div', 'trailer-preview');
        const stage = makeElement('div', 'trailer-stage');

        const canvas = document.createElement('canvas');
        canvas.className = 'trailer-canvas';
        canvas.width = 800;
        canvas.height = 450;
        stage.append(canvas);

        const mediaClips = trailer.clips.filter(clip => clip.sourceUrl);
        const youtubeClips = mediaClips.filter(clip => youtubeVideoId(clip.sourceUrl));
        const fileClips = mediaClips.filter(clip => !youtubeVideoId(clip.sourceUrl));
        const video = fileClips.length && youtubeClips.length === 0 ? document.createElement('video') : null;
        if (video) {
            video.className = 'trailer-video';
            video.preload = 'auto';
            video.playsInline = true;
            video.controls = false;
            video.setAttribute('playsinline', '');
            video.setAttribute('aria-label', format(ui.trailerFootage, { title: trailer.title }));
            stage.append(video);
            stage.classList.add('has-media');
        }
        if (youtubeClips.length) {
            stage.classList.add('has-media', 'has-youtube');
        }

        stage.append(makeElement('span', 'trailer-kicker', ui.trailerKicker));
        stage.append(makeElement('h3', 'trailer-title', trailer.title));
        stage.append(makeElement('p', 'trailer-subtitle', trailer.subtitle));
        const shots = makeElement('div', 'trailer-shots');
        trailer.clips.forEach((clip, index) => {
            shots.append(makeElement('span', 'trailer-shot', format(ui.shot, {
                index: String(index + 1).padStart(2, '0'),
                clipId: clip.clipId
            })));
        });
        stage.append(shots);

        const context = canvas.getContext('2d');
        let animationFrame = 0;
        let animationStart = null;
        const seed = [...trailer.freezeFrameSeed].reduce((value, character) => (value * 33 + character.charCodeAt(0)) >>> 0, 17);
        const drawFrame = timestamp => {
            if (!context) return;
            if (animationStart === null) animationStart = timestamp;
            const elapsed = timestamp - animationStart;
            const width = canvas.width;
            const height = canvas.height;
            const time = elapsed * 0.001;
            const hue = seed % 360;
            const gradient = context.createLinearGradient(0, 0, width, height);
            gradient.addColorStop(0, `hsl(${hue} 18% 10%)`);
            gradient.addColorStop(.55, `hsl(${(hue + 42) % 360} 20% 18%)`);
            gradient.addColorStop(1, `hsl(${(hue + 95) % 360} 16% 8%)`);
            context.fillStyle = gradient;
            context.fillRect(0, 0, width, height);

            for (let line = 0; line < 9; line++) {
                const offset = ((line * 83 + time * (32 + line * 3)) % (width + 180)) - 90;
                context.save();
                context.translate(offset, height * (.18 + line * .065));
                context.rotate(-.32 + line * .08 + Math.sin(time + line) * .05);
                context.strokeStyle = `hsla(${(hue + line * 13) % 360} 55% 72% / ${.12 + line * .018})`;
                context.lineWidth = 1 + (line % 3);
                context.beginPath();
                context.moveTo(-180, 0);
                context.bezierCurveTo(80, -90, 300, 90, 980, 0);
                context.stroke();
                context.restore();
            }

            const pulse = 70 + Math.sin(time * 2.2) * 18;
            context.strokeStyle = `hsla(${(hue + 90) % 360} 70% 78% / .35)`;
            context.lineWidth = 2;
            context.beginPath();
            context.arc(width - 120, 100, pulse, 0, Math.PI * 2);
            context.stroke();

            if (elapsed <= trailer.durationSec * 1000) {
                animationFrame = requestAnimationFrame(drawFrame);
            }
        };

        const actions = makeElement('div', 'trailer-actions');
        const play = makeElement('button', 'play-button', `▶ ${ui.playPreview}`);
        play.type = 'button';
        play.addEventListener('click', () => {
            stage.classList.remove('is-playing');
            void stage.offsetWidth;
            stage.classList.add('is-playing');
            cancelAnimationFrame(animationFrame);
            animationStart = null;
            animationFrame = requestAnimationFrame(drawFrame);

            if (youtubeClips.length) {
                const clip = youtubeClips[0];
                const videoId = youtubeVideoId(clip.sourceUrl);
                stage.querySelector('.trailer-youtube')?.remove();
                const iframe = document.createElement('iframe');
                iframe.className = 'trailer-youtube';
                iframe.src = `https://www.youtube.com/embed/${videoId}?autoplay=1&rel=0&modestbranding=1`;
                iframe.title = format(ui.trailerFootage, { title: trailer.title });
                iframe.allow = 'accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share';
                iframe.allowFullscreen = true;
                iframe.referrerPolicy = 'strict-origin-when-cross-origin';
                stage.append(iframe);
                return;
            }

            if (!video) {
                window.setTimeout(() => {
                    cancelAnimationFrame(animationFrame);
                    stage.classList.remove('is-playing');
                }, trailer.durationSec * 1000);
                return;
            }

            const audio = trailer.audioSourceUrl ? new Audio(trailer.audioSourceUrl) : null;
            let currentClip = 0;
            let advancing = false;
            const finish = () => {
                video.pause();
                audio?.pause();
                stage.classList.remove('is-playing');
            };
            const playClip = index => {
                if (index >= mediaClips.length) {
                    finish();
                    return;
                }
                currentClip = index;
                advancing = false;
                const clip = mediaClips[index];
                let shotStart = 0;
                const startPlayback = () => {
                    if (index !== currentClip) return;
                    video.playbackRate = clip.playbackRate;
                    video.style.setProperty('--shot-zoom', String(clip.zoomEnd));
                    video.style.filter = `saturate(${0.75 + clip.colorPreset * 0.12}) hue-rotate(${clip.colorPreset * 9}deg)`;
                    video.play().catch(() => {
                        statusMessage.textContent = format(ui.clipPlayFailed, { clipId: clip.clipId });
                        statusMessage.classList.add('error');
                        finish();
                    });
                };
                const prepareAndPlay = () => {
                    if (index !== currentClip) return;
                    const maxStart = Math.max(0, (video.duration || 0) - clip.durationSec - 0.05);
                    shotStart = Math.min(clip.startSec, maxStart);
                    const afterSeek = () => {
                        video.onseeked = null;
                        startPlayback();
                    };
                    if (Math.abs((video.currentTime || 0) - shotStart) > 0.05) {
                        video.onseeked = afterSeek;
                        video.currentTime = shotStart;
                    } else {
                        startPlayback();
                    }
                };
                const advance = () => {
                    if (advancing || index !== currentClip) return;
                    advancing = true;
                    playClip(index + 1);
                };
                video.onloadedmetadata = prepareAndPlay;
                video.ontimeupdate = () => {
                    if (video.currentTime >= shotStart + clip.durationSec) advance();
                };
                video.onended = advance;
                video.onerror = () => {
                    statusMessage.textContent = format(ui.clipLoadFailed, { clipId: clip.clipId });
                    statusMessage.classList.add('error');
                    finish();
                };
                video.src = clip.sourceUrl;
                video.load();
            };

            if (audio) audio.play().catch(() => {
                statusMessage.textContent = format(ui.audioPlayFailed, { trackId: trailer.audioTrackId });
                statusMessage.classList.add('error');
            });
            playClip(0);
        });
        actions.append(play, makeElement('span', '', format(ui.generatedShots, {
            count: trailer.clips.length,
            trackId: trailer.audioTrackId
        })));
        preview.append(stage, actions);
        drawFrame(0);
        return preview;
    }

    function makeDetails(movie) {
        const details = makeElement('div', 'movie-details');
        const reviewsBlock = makeElement('section', 'detail-block');
        reviewsBlock.append(makeElement('h3', 'detail-label', ui.audienceResponse));
        reviewsBlock.append(makeElement('p', 'likes-count', format(ui.likesCount, { count: movie.likes })));
        reviewsBlock.append(makeReviewList(movie.reviews));

        const trailerBlock = makeElement('section', 'detail-block');
        trailerBlock.append(makeElement('h3', 'detail-label', ui.trailerRecipe));
        trailerBlock.append(makeTrailer(movie));
        details.append(reviewsBlock, trailerBlock);
        return details;
    }

    function toggleDetails(button, panel, openLabel, closeLabel, wrapper = panel) {
        const isExpanded = button.getAttribute('aria-expanded') === 'true';
        button.setAttribute('aria-expanded', String(!isExpanded));
        button.textContent = isExpanded ? openLabel : closeLabel;
        panel.hidden = isExpanded;
        wrapper.hidden = isExpanded;
    }

    function makeTableRow(movie) {
        const row = makeElement('tr');
        const index = makeElement('td', 'index-column', String(movie.sequenceIndex).padStart(3, '0'));
        const titleCell = makeElement('td');
        titleCell.append(makeElement('strong', 'movie-title', movie.title));
        titleCell.append(makeElement('span', 'movie-meta', movie.genre));
        const actors = makeElement('td', 'actor-list', movie.actors.join(', '));
        const year = makeElement('td', '', String(movie.year));
        const genre = makeElement('td', '', movie.genre);
        const detailsCell = makeElement('td', 'details-column');
        const button = makeElement('button', 'detail-button', ui.detailsOpen);
        button.type = 'button';
        button.setAttribute('aria-expanded', 'false');
        detailsCell.append(button);
        row.append(index, titleCell, actors, year, genre, detailsCell);

        const detailRow = makeElement('tr', 'movie-detail-row');
        const detailCell = makeElement('td');
        detailCell.colSpan = 6;
        const details = makeDetails(movie);
        details.hidden = true;
        detailCell.append(details);
        detailRow.append(detailCell);
        detailRow.hidden = true;
        button.addEventListener('click', () => toggleDetails(button, details, ui.detailsOpen, ui.detailsClose, detailRow));
        return [row, detailRow];
    }

    function makeGalleryCard(movie) {
        const card = makeElement('article', 'movie-card');
        const art = makeElement('div', 'card-art');
        art.append(makeElement('span', 'card-index', format(ui.filmIndex, { index: String(movie.sequenceIndex).padStart(3, '0') })));
        art.append(makeElement('h3', 'card-art-title', movie.title));
        art.append(makeElement('span', 'card-year', String(movie.year)));
        const body = makeElement('div', 'card-body');
        body.append(makeElement('span', 'card-genre', movie.genre));
        body.append(makeElement('p', 'card-actors', movie.actors.join(' · ')));
        const button = makeElement('button', 'card-detail-button', ui.reviewsTrailer);
        button.type = 'button';
        button.setAttribute('aria-expanded', 'false');
        const details = makeDetails(movie);
        details.classList.add('card-details');
        details.hidden = true;
        button.addEventListener('click', () => toggleDetails(button, details, ui.reviewsTrailer, ui.detailsClose));
        body.append(button, details);
        card.append(art, body);
        return card;
    }

    function renderPage(data, append = false) {
        if (!append) {
            tableRows.replaceChildren();
            gallery.replaceChildren();
        }
        data.items.forEach(movie => {
            const [row, detailRow] = makeTableRow(movie);
            tableRows.append(row, detailRow);
            gallery.append(makeGalleryCard(movie));
        });
        state.page = data.page;
        state.pageSize = data.pageSize;
        pageLabel.textContent = format(ui.page, { page: data.page });
        previousButton.disabled = data.page <= 1;
        resultSummary.textContent = format(ui.filmsSeed, { count: data.items.length, seed: data.seed });
        statusMessage.textContent = '';
        statusMessage.classList.remove('error');
        syncUrl();
    }

    async function loadPage(page, append = false) {
        if (append && state.loading) return;
        state.controller?.abort();
        const controller = new AbortController();
        state.controller = controller;
        state.loading = true;
        statusMessage.textContent = ui.generating;
        statusMessage.classList.remove('error');
        const query = new URLSearchParams({
            pageNumber: String(page),
            ...currentQuery()
        });
        try {
            const response = await fetch(`${endpoint}&${query.toString()}`, {
                headers: { Accept: 'application/json' },
                signal: controller.signal
            });
            const data = await response.json();
            if (!response.ok) throw new Error(data.message || ui.generateFailed);
            renderPage(data, append);
        } catch (error) {
            if (error.name !== 'AbortError') {
                statusMessage.textContent = error.message || ui.serverFailed;
                statusMessage.classList.add('error');
            }
        } finally {
            if (state.controller === controller) {
                state.loading = false;
                state.controller = null;
            }
        }
    }

    function resetAndGenerate() {
        state.page = 1;
        gallery.scrollTop = 0;
        window.scrollTo({ top: 0, behavior: 'smooth' });
        loadPage(1);
    }

    function switchLocale() {
        const url = new URL(window.location.pathname, window.location.origin);
        const query = currentQuery();
        url.searchParams.set('locale', query.locale);
        url.searchParams.set('seed', query.seed);
        url.searchParams.set('likesAverage', query.likesAverage);
        url.searchParams.set('reviewsAverage', query.reviewsAverage);
        window.location.assign(url);
    }

    form.addEventListener('submit', event => {
        event.preventDefault();
        resetAndGenerate();
    });
    localeInput.addEventListener('change', switchLocale);
    [likesInput, reviewsInput].forEach(input => input.addEventListener('change', resetAndGenerate));
    seedInput.addEventListener('change', resetAndGenerate);
    randomSeedButton.addEventListener('click', () => {
        const bytes = new Uint32Array(2);
        crypto.getRandomValues(bytes);
        seedInput.value = String((BigInt(bytes[0]) << 32n) | BigInt(bytes[1]));
        resetAndGenerate();
    });

    document.querySelectorAll('.view-button').forEach(button => {
        button.addEventListener('click', () => {
            state.mode = button.dataset.view;
            document.querySelectorAll('.view-button').forEach(item => {
                const selected = item === button;
                item.classList.toggle('active', selected);
                item.setAttribute('aria-pressed', String(selected));
            });
            const isGallery = state.mode === 'gallery';
            tableView.hidden = isGallery;
            galleryView.hidden = !isGallery;
            if (isGallery) {
                resetAndGenerate();
                state.observer?.observe(sentinel);
            } else {
                state.observer?.unobserve(sentinel);
                resetAndGenerate();
            }
        });
    });

    previousButton.addEventListener('click', () => {
        if (state.page > 1) loadPage(state.page - 1);
    });
    nextButton.addEventListener('click', () => loadPage(state.page + 1));

    if ('IntersectionObserver' in window) {
        state.observer = new IntersectionObserver(entries => {
            if (entries.some(entry => entry.isIntersecting) && state.mode === 'gallery' && !state.loading) {
                loadPage(state.page + 1, true);
            }
        }, { rootMargin: '360px' });
    }

    if (initialData) {
        renderPage(initialData);
    } else if (document.querySelector('.setup-notice')) {
        resultSummary.textContent = ui.setupRequired;
        statusMessage.textContent = ui.setupHint;
    }
})();
