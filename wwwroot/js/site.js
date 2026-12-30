(() => {
    const form = document.getElementById('generator-controls');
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

    const state = { page: 1, pageSize: 12, mode: 'table', loading: false, observer: null, controller: null };

    function makeElement(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    }

    function makeReviewList(reviews) {
        const list = makeElement('ul', 'review-list');
        if (reviews.length === 0) {
            list.append(makeElement('li', 'review-item', 'No reviews for this generation setting.'));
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
        const video = mediaClips.length ? document.createElement('video') : null;
        if (video) {
            video.className = 'trailer-video';
            video.preload = 'metadata';
            video.playsInline = true;
            video.setAttribute('aria-label', `Trailer footage for ${trailer.title}`);
            stage.append(video);
        }

        stage.append(makeElement('span', 'trailer-kicker', 'Trailer recipe · 07 sec'));
        stage.append(makeElement('h3', 'trailer-title', trailer.title));
        stage.append(makeElement('p', 'trailer-subtitle', trailer.subtitle));
        const shots = makeElement('div', 'trailer-shots');
        trailer.clips.forEach((clip, index) => {
            shots.append(makeElement('span', 'trailer-shot', `SHOT 0${index + 1} · ${clip.clipId}`));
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
        const play = makeElement('button', 'play-button', '▶ Play preview');
        play.type = 'button';
        play.addEventListener('click', () => {
            stage.classList.remove('is-playing');
            void stage.offsetWidth;
            stage.classList.add('is-playing');
            cancelAnimationFrame(animationFrame);
            animationStart = null;
            animationFrame = requestAnimationFrame(drawFrame);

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
                video.onloadedmetadata = () => {
                    if (index !== currentClip) return;
                    const start = Math.min(clip.startSec, Math.max(0, video.duration - 0.1));
                    video.currentTime = start;
                    video.playbackRate = clip.playbackRate;
                    video.style.setProperty('--shot-zoom', String(clip.zoomEnd));
                    video.style.filter = `saturate(${0.75 + clip.colorPreset * 0.12}) hue-rotate(${clip.colorPreset * 9}deg)`;
                    video.play().catch(() => {
                        statusMessage.textContent = `Could not play trailer clip ${clip.clipId}. Check its storage_path and browser media format.`;
                        statusMessage.classList.add('error');
                        finish();
                    });
                };
                const advance = () => {
                    if (advancing || index !== currentClip) return;
                    advancing = true;
                    playClip(index + 1);
                };
                video.ontimeupdate = () => {
                    if (video.currentTime >= clip.startSec + clip.durationSec) advance();
                };
                video.onended = advance;
                video.onerror = () => {
                    statusMessage.textContent = `Could not load trailer clip ${clip.clipId}. Check its storage_path and browser media format.`;
                    statusMessage.classList.add('error');
                    finish();
                };
                video.src = clip.sourceUrl;
                video.load();
            };

            if (audio) audio.play().catch(() => {
                statusMessage.textContent = `Could not play audio track ${trailer.audioTrackId}. Check its storage_path and browser media format.`;
                statusMessage.classList.add('error');
            });
            playClip(0);
        });
        actions.append(play, makeElement('span', '', `${trailer.clips.length} generated shots · ${trailer.audioTrackId}`));
        preview.append(stage, actions);
        drawFrame(0);
        return preview;
    }

    function makeDetails(movie) {
        const details = makeElement('div', 'movie-details');
        const reviewsBlock = makeElement('section', 'detail-block');
        reviewsBlock.append(makeElement('h3', 'detail-label', 'Audience response'));
        reviewsBlock.append(makeElement('p', 'likes-count', `♥  ${movie.likes} likes`));
        reviewsBlock.append(makeReviewList(movie.reviews));

        const trailerBlock = makeElement('section', 'detail-block');
        trailerBlock.append(makeElement('h3', 'detail-label', 'Trailer recipe'));
        trailerBlock.append(makeTrailer(movie));
        details.append(reviewsBlock, trailerBlock);
        return details;
    }

    function toggleDetails(button, panel, wrapper = panel) {
        const isExpanded = button.getAttribute('aria-expanded') === 'true';
        button.setAttribute('aria-expanded', String(!isExpanded));
        button.textContent = isExpanded ? 'Details +' : 'Close −';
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
        const button = makeElement('button', 'detail-button', 'Details +');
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
        button.addEventListener('click', () => toggleDetails(button, details, detailRow));
        return [row, detailRow];
    }

    function makeGalleryCard(movie) {
        const card = makeElement('article', 'movie-card');
        const art = makeElement('div', 'card-art');
        art.append(makeElement('span', 'card-index', `FILM ${String(movie.sequenceIndex).padStart(3, '0')}`));
        art.append(makeElement('h3', 'card-art-title', movie.title));
        art.append(makeElement('span', 'card-year', String(movie.year)));
        const body = makeElement('div', 'card-body');
        body.append(makeElement('span', 'card-genre', movie.genre));
        body.append(makeElement('p', 'card-actors', movie.actors.join(' · ')));
        const button = makeElement('button', 'card-detail-button', 'Reviews & trailer +');
        button.type = 'button';
        button.setAttribute('aria-expanded', 'false');
        const details = makeDetails(movie);
        details.classList.add('card-details');
        details.hidden = true;
        button.addEventListener('click', () => toggleDetails(button, details));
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
        pageLabel.textContent = `Page ${data.page}`;
        previousButton.disabled = data.page <= 1;
        resultSummary.textContent = `${data.items.length} films · seed ${data.seed}`;
        statusMessage.textContent = '';
        statusMessage.classList.remove('error');
    }

    async function loadPage(page, append = false) {
        if (append && state.loading) return;
        state.controller?.abort();
        const controller = new AbortController();
        state.controller = controller;
        state.loading = true;
        statusMessage.textContent = 'Generating films on the server…';
        statusMessage.classList.remove('error');
        const query = new URLSearchParams({
            pageNumber: String(page),
            locale: localeInput.value,
            seed: seedInput.value.trim(),
            likesAverage: likesInput.value,
            reviewsAverage: reviewsInput.value
        });
        try {
            const response = await fetch(`${endpoint}&${query.toString()}`, {
                headers: { Accept: 'application/json' },
                signal: controller.signal
            });
            const data = await response.json();
            if (!response.ok) throw new Error(data.message || 'Could not generate this page.');
            renderPage(data, append);
        } catch (error) {
            if (error.name !== 'AbortError') {
                statusMessage.textContent = error.message || 'The server could not generate films.';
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

    form.addEventListener('submit', event => {
        event.preventDefault();
        resetAndGenerate();
    });
    [localeInput, likesInput, reviewsInput].forEach(input => input.addEventListener('change', resetAndGenerate));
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
        resultSummary.textContent = 'Database setup required';
        statusMessage.textContent = 'Generation starts as soon as an enabled locale and its dictionaries are available.';
    }
})();
