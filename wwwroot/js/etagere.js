// Accueil : le bouton « Autres livres » remplace les 8 livres de l'étagère.
// Chaque position est calculée avec le temps écoulé t : les livres et la poussière suivent la même horloge.

const etagere = document.getElementById('etagere');
const bouton = document.getElementById('autres-livres');

if (bouton) {
    const GRAVITE = 7000;   // pixels par seconde²
    const MARGE = 16;       // la poussière dépasse un peu de chaque côté
    const PLANCHE = 110;    // hauteur de la planche dans le canvas
    const PAR_LOT = 8;

    const canvas = document.getElementById('poussiere');
    const dessin = canvas.getContext('2d');
    const compteur = document.getElementById('numero-lot');
    const calme = matchMedia('(prefers-reduced-motion: reduce)');
    const places = [...etagere.children];
    const modele = places[0].firstElementChild.cloneNode(true);

    let livres = places.map(li => lireDos(li.firstElementChild));
    let complet = false;      // la liste entière est-elle chargée ?
    let lot = 0;
    let occupe = false;
    let colonnes = [];
    let grains = [];
    let boucle = 0;
    let debut = 0, avant = 0, fin = 0;

    const hasard = (min, max) => min + Math.random() * (max - min);
    const signe = () => Math.random() < 0.5 ? -1 : 1;

    // ---------- Les livres ----------
    function lireDos(dos) {
        return {
            titre: dos.title,
            isbn: new URL(dos.href).searchParams.get('recherche'),
            categorie: dos.className.match(/cat-\d+/)?.[0]
        };
    }

    // Le serveur envoie les 8 derniers livres. Les autres viennent de la page Livres, au premier clic.
    async function chargerLivres() {
        const reponse = await fetch(new URL(modele.href).pathname);
        if (!reponse.ok) throw new Error(reponse.status);
        const page = new DOMParser().parseFromString(await reponse.text(), 'text/html');
        const dejaLa = new Set(livres.map(l => l.isbn));
        for (const livre of page.querySelectorAll('.livre')) {
            const isbn = livre.querySelector('.livre-isbn').textContent.trim();
            if (dejaLa.has(isbn)) continue;
            livres.push({
                titre: livre.querySelector('.livre-titre').textContent.trim(),
                isbn,
                categorie: livre.className.match(/cat-\d+/)?.[0]
            });
        }
        complet = true;
    }

    function creerDos(livre) {
        const dos = modele.cloneNode(true);
        const adresse = new URL(modele.href);
        adresse.searchParams.set('recherche', livre.isbn);
        dos.href = adresse;
        dos.title = livre.titre;
        dos.className = 'dos ' + livre.categorie;
        dos.firstElementChild.textContent = livre.titre;
        return dos;
    }

    async function changer(sens) {
        if (occupe) return;
        occupe = true;
        try {
            if (!complet) await chargerLivres();
        } catch (erreur) {
            console.warn('Autres livres non chargés', erreur);
            occupe = false;
            return;
        }

        const lots = Math.ceil(livres.length / PAR_LOT);
        if (lots < 2) { occupe = false; return; }
        lot = (lot + sens + lots) % lots;
        compteur.textContent = `${lot + 1} / ${lots}`;
        // Le dernier lot est complété avec les premiers livres.
        demarrer(places.map((_, i) => creerDos(livres[(lot * PAR_LOT + i) % livres.length])));
    }

    // ---------- Le déroulement ----------
    function demarrer(entrants) {
        const largeur = etagere.clientWidth;
        const arc = parseFloat(getComputedStyle(etagere).getPropertyValue('--arc'));
        // Hauteur du plafond de l'alcôve, mesurée depuis le haut de l'étagère (voir .etagere::before).
        const plafond = x => {
            const ecart = Math.min(1, Math.abs(x - largeur / 2) / (largeur / 2));
            return -72 + arc * (1 - Math.sqrt(1 - ecart * ecart));
        };
        const delais = places.map((_, i) => i * 0.05).sort(() => Math.random() - 0.5);

        colonnes = places.map((li, i) => {
            const haut = li.offsetTop, hauteur = li.offsetHeight, gauche = li.offsetLeft, large = li.offsetWidth;
            const chute = haut + hauteur - plafond(gauche + large / 2) + hasard(0, 60);
            const entree = delais[i] + Math.sqrt(2 * hauteur / GRAVITE) + 0.13;

            // On ne voit le livre qu'entre le plafond de l'alcôve et le dessus de la planche.
            const debord = 24;
            const [a, b] = [gauche - debord, gauche + large + debord];
            li.style.clipPath = `polygon(${-debord}px ${plafond(a) - haut}px, 50% ${plafond((a + b) / 2) - haut}px, `
                + `${large + debord}px ${plafond(b) - haut}px, ${large + debord}px 100%, ${-debord}px 100%)`;

            const colonne = {
                li, sortant: li.firstElementChild, entrant: entrants[i], hauteur, chute, entree,
                depart: delais[i],
                atterrit: entree + Math.sqrt(2 * chute / GRAVITE),
                penchantSortie: signe() * hasard(2, 4),
                penchantEntree: signe() * hasard(3, 4.5),
                choc: signe() * 1.5,
                x: gauche + large / 2, large, pose: false, coups: []
            };
            colonne.sortant.inert = true;
            colonne.entrant.style.opacity = 0;
            li.append(colonne.entrant);
            return colonne;
        });

        etagere.classList.add('en-mouvement');
        fin = calme.matches ? 0.25 : Math.max(...colonnes.map(c => c.atterrit)) + 0.3;
        ajusterCanvas();
        debut = avant = performance.now();
        if (!boucle) boucle = requestAnimationFrame(image);
    }

    function image(maintenant) {
        const t = Math.max(0, (maintenant - debut) / 1000);
        const pas = Math.min(0.05, Math.max(0, (maintenant - avant) / 1000));
        avant = maintenant;

        dessin.clearRect(0, 0, canvas.clientWidth, canvas.clientHeight);
        if (colonnes.length > 0) {
            if (t >= fin) poserLivres();
            else if (calme.matches) fondu(t / fin);
            else colonnes.forEach((c, i) => bouger(c, i, t));
        }
        dessinerPoussiere(pas);

        // Plus rien ne bouge : la boucle s'arrête.
        boucle = colonnes.length > 0 || grains.length > 0 ? requestAnimationFrame(image) : 0;
    }

    function fondu(p) {
        for (const c of colonnes) {
            c.sortant.style.opacity = 1 - p;
            c.entrant.style.opacity = p;
        }
    }

    function bouger(c, i, t) {
        // L'ancien livre tombe derrière la planche.
        const s = Math.max(0, t - c.depart);
        const descente = GRAVITE * s * s / 2;
        const p = Math.min(1, descente / c.hauteur);
        c.sortant.style.transform = `translateY(${descente}px) rotate(${c.penchantSortie * p}deg)`;
        c.sortant.style.opacity = 1 - 0.6 * p * p;

        if (t < c.entree) return;
        c.entrant.style.opacity = 1;

        // Le nouveau livre tombe du plafond.
        if (t < c.atterrit) {
            const chute = t - c.entree;
            const angle = c.penchantEntree + (c.choc - c.penchantEntree) * chute / (c.atterrit - c.entree);
            c.entrant.style.transform = `translateY(${GRAVITE * chute * chute / 2 - c.chute}px) rotate(${angle}deg)`;
            return;
        }

        if (!c.pose) atterrir(c, i);

        // Après le choc : un petit rebond, puis le livre se redresse.
        const apres = t - c.atterrit;
        const rebond = apres < 0.11 ? 6 * Math.sin(Math.PI * apres / 0.11)
            : apres < 0.17 ? 1.5 * Math.sin(Math.PI * (apres - 0.11) / 0.06) : 0;
        let x = 0;
        let angle = c.choc * Math.exp(-apres / 0.06) * Math.cos(apres * 28);
        for (const coup of c.coups) {
            const depuis = t - coup.instant;
            const force = coup.sens * Math.exp(-depuis / 0.08) * Math.sin(Math.min(1, depuis / 0.2) * Math.PI) * 1.6;
            x += 2.5 * force;
            angle += 1.6 * force;
        }
        c.entrant.style.transform = `translate(${x}px, ${-rebond}px) rotate(${angle}deg)`;

        // L'ombre sous le livre, juste après le choc.
        if (apres < 0.2) {
            dessin.fillStyle = `rgba(66, 48, 22, ${0.35 * (1 - apres / 0.2)})`;
            dessin.beginPath();
            dessin.ellipse(c.x + MARGE, PLANCHE + 2, c.large * 0.55, 3, 0, 0, 2 * Math.PI);
            dessin.fill();
        }
    }

    function atterrir(c, i) {
        c.pose = true;
        souffler(c.x - c.large / 2, c.x + c.large / 2);
        for (const cote of [-1, 1]) {
            const voisin = colonnes[i + cote];
            if (!voisin?.pose) continue;
            voisin.coups.push({ instant: c.atterrit, sens: cote });
            frotter(c.x + cote * c.large / 2);
        }
    }

    // Remet l'étagère au repos, même au milieu d'une chute.
    function poserLivres() {
        for (const c of colonnes) {
            c.sortant.remove();
            c.entrant.removeAttribute('style');
            c.li.style.clipPath = '';
        }
        colonnes = [];
        etagere.classList.remove('en-mouvement');
        occupe = false;
    }

    function arreter() {
        if (!boucle) return;
        cancelAnimationFrame(boucle);
        boucle = 0;
        grains = [];
        dessin.clearRect(0, 0, canvas.clientWidth, canvas.clientHeight);
        poserLivres();
    }

    // ---------- La poussière ----------
    function ajusterCanvas() {
        const densite = devicePixelRatio || 1;
        canvas.width = canvas.clientWidth * densite;
        canvas.height = canvas.clientHeight * densite;
        dessin.setTransform(densite, 0, 0, densite, 0, 0);
    }

    // Sépia : visible sur le mur clair. Parchemin : visible sur les livres foncés.
    const SEPIA = '148, 128, 102', PARCHEMIN = '244, 236, 222';

    function grain(x, y, vx, vy, taille, couleur, force) {
        grains.push({ x: x + MARGE, y, vx, vy, taille, couleur, force, age: 0, vie: hasard(0.45, 0.75) });
    }

    function souffler(gauche, droite) {
        for (let n = 0; n < 8; n++) {
            const cote = n % 2 ? 1 : -1;
            grain(cote > 0 ? droite : gauche, PLANCHE - hasard(0, 4), cote * hasard(30, 130), -hasard(10, 50),
                hasard(5, 10), SEPIA, hasard(0.18, 0.32));
        }
        for (let n = 0; n < 4; n++) {
            grain(hasard(gauche, droite), PLANCHE - hasard(2, 10), hasard(-30, 30), -hasard(30, 80),
                hasard(3, 5), PARCHEMIN, hasard(0.25, 0.4));
        }
    }

    // Deux livres se touchent : quelques grains montent entre eux.
    function frotter(x) {
        for (let n = 0; n < 4; n++) {
            grain(x, PLANCHE - hasard(10, 60), hasard(-12, 12), -hasard(20, 60), hasard(3, 4.5), PARCHEMIN, hasard(0.25, 0.4));
        }
    }

    function dessinerPoussiere(pas) {
        const frein = Math.exp(-4 * pas);
        grains = grains.filter(g => (g.age += pas) < g.vie);
        for (const g of grains) {
            g.vx *= frein;
            g.vy = g.vy * frein - 30 * pas;
            g.x += g.vx * pas;
            g.y += g.vy * pas;
            const p = g.age / g.vie;
            const rayon = g.taille * (1 + 0.6 * p);
            const flou = dessin.createRadialGradient(g.x, g.y, 0, g.x, g.y, rayon);
            flou.addColorStop(0, `rgba(${g.couleur}, ${g.force * (1 - p)})`);
            flou.addColorStop(1, `rgba(${g.couleur}, 0)`);
            dessin.fillStyle = flou;
            dessin.fillRect(g.x - rayon, g.y - rayon, 2 * rayon, 2 * rayon);
        }
    }

    // ---------- Les commandes ----------
    bouton.hidden = false;
    bouton.addEventListener('click', () => changer(1));

    // La molette change les livres seulement si la page n'a rien à faire défiler : on ne bloque jamais le défilement.
    let cumul = 0, dernierCran = 0, gesteUtilise = false;
    addEventListener('wheel', evenement => {
        // Un nouveau geste commence après 250 ms sans molette : l'élan du pavé tactile ne compte pas deux fois.
        if (evenement.timeStamp - dernierCran > 250) { cumul = 0; gesteUtilise = false; }
        dernierCran = evenement.timeStamp;
        if (gesteUtilise || occupe) { gesteUtilise = true; return; }

        const page = document.documentElement;
        if (evenement.ctrlKey || page.scrollHeight > page.clientHeight + 1) return;

        cumul += evenement.deltaY * (evenement.deltaMode === 1 ? 16 : 1);
        if (Math.abs(cumul) >= 60) {
            gesteUtilise = true;
            changer(Math.sign(cumul));
        }
    }, { passive: true });

    addEventListener('resize', arreter);
    document.addEventListener('visibilitychange', () => { if (document.hidden) arreter(); });
}
