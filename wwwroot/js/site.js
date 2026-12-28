// Interactivité des pages Livres, Étudiants et Emprunts. Aucun framework.

// « Étranger » et « etranger » doivent donner le même résultat.
function simplifier(texte) {
    return texte.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase().trim();
}

// ---------- Livres ----------
const listeLivres = document.getElementById('livres');

if (listeLivres) {
    const formulaire = document.getElementById('recherche-livres');
    const champ = formulaire.elements.recherche;
    const boutonsCategorie = document.querySelectorAll('.categories button');
    const boutonsVue = document.querySelectorAll('.choix-vue button');
    let categorie = '';

    function filtrerLivres() {
        let mot = simplifier(champ.value);
        // Un ISBN peut être écrit avec des tirets : 978-0-13-235088-4.
        if (/^[\d\s-]+x?$/.test(mot)) mot = mot.replace(/[\s-]/g, '');

        let nombre = 0;
        listeLivres.querySelectorAll('.livre').forEach(livre => {
            const visible = simplifier(livre.dataset.recherche).includes(mot)
                && (categorie === '' || livre.dataset.categorie === categorie);
            livre.hidden = !visible;
            if (visible) nombre++;
        });
        document.getElementById('nb-livres').textContent = nombre + (nombre > 1 ? ' livres' : ' livre');
        document.getElementById('aucun-livre').hidden = nombre > 0;
    }

    champ.addEventListener('input', filtrerLivres);
    formulaire.addEventListener('submit', evenement => {
        evenement.preventDefault();
        filtrerLivres();
    });

    boutonsCategorie.forEach(bouton => bouton.addEventListener('click', () => {
        categorie = bouton.dataset.categorie;
        boutonsCategorie.forEach(b => b.setAttribute('aria-pressed', b === bouton));
        filtrerLivres();
    }));

    // Grille ou tableau : le choix est gardé dans le navigateur.
    function afficherVue(vue) {
        listeLivres.dataset.vue = vue;
        boutonsVue.forEach(b => b.setAttribute('aria-pressed', b.dataset.vue === vue));
    }
    boutonsVue.forEach(bouton => bouton.addEventListener('click', () => {
        afficherVue(bouton.dataset.vue);
        localStorage.setItem('vueLivres', bouton.dataset.vue);
    }));
    if (localStorage.getItem('vueLivres') === 'tableau') afficherVue('tableau');

    // Depuis l'accueil, le serveur envoie seulement les livres trouvés.
    // On charge les autres pour pouvoir changer la recherche sans recharger la page.
    if (new URLSearchParams(location.search).get('recherche')) {
        fetch(formulaire.action)
            .then(reponse => reponse.ok ? reponse.text() : Promise.reject(reponse.status))
            .then(html => {
                const page = new DOMParser().parseFromString(html, 'text/html');
                listeLivres.querySelectorAll('.livre').forEach(livre => livre.remove());
                listeLivres.append(...page.querySelectorAll('.livre'));
                filtrerLivres();
            })
            .catch(erreur => console.warn('Liste complète non chargée', erreur));
    }

    // Aperçu : on recopie les informations du livre cliqué dans la fenêtre.
    const apercu = document.getElementById('apercu');
    apercu.addEventListener('show.bs.modal', evenement => {
        const livre = evenement.relatedTarget.closest('.livre');
        const zone = nom => apercu.querySelector(`[data-apercu="${nom}"]`);

        zone('titre').textContent = livre.querySelector('.livre-titre').textContent;
        for (const nom of ['auteur', 'isbn', 'categorie', 'annee']) {
            zone(nom).textContent = livre.querySelector('.livre-' + nom).textContent;
        }
        zone('couverture').className = livre.className.replace('livre ', '');
        zone('couverture').replaceChildren(livre.querySelector('.couverture').cloneNode(true));
        zone('actions').replaceChildren(...[...livre.querySelectorAll('.livre-actions a')].map((lien, i) => {
            const copie = lien.cloneNode(true);
            copie.className = 'btn ' + ['btn-primary', 'btn-outline-secondary', 'btn-outline-danger'][i];
            return copie;
        }));
    });
}

// ---------- Étudiants ----------
const champEtudiants = document.getElementById('recherche-etudiants');

if (champEtudiants) {
    const lignes = document.querySelectorAll('#etudiants [data-student-row]');
    const total = lignes.length;

    champEtudiants.addEventListener('input', () => {
        const recherche = simplifier(champEtudiants.value);
        const mots = recherche.split(/\s+/);
        let nombre = 0;
        lignes.forEach(ligne => {
            const texte = simplifier(ligne.dataset.recherche);
            ligne.hidden = !mots.every(mot => texte.includes(mot));
            if (!ligne.hidden) nombre++;
        });

        const compteur = nombre === 0 ? '0 résultat' : nombre + (nombre > 1 ? ' étudiants' : ' étudiant');
        document.getElementById('nb-etudiants').textContent = recherche ? `${compteur} sur ${total}` : compteur;
        document.querySelector('#etudiants [data-empty-state]').hidden = nombre > 0;
    });
}

// ---------- Emprunts ----------
// Le serveur calcule déjà le retard. Ici, on le recalcule avec la date du jour,
// pour une page restée ouverte depuis hier.
document.querySelectorAll('#emprunts .etat-cours').forEach(etat => {
    const ligne = etat.closest('tr');
    const [jour, mois, annee] = ligne.querySelector('.date-limite').textContent.trim().split('/').map(Number);
    if (new Date().setHours(0, 0, 0, 0) > new Date(annee, mois - 1, jour)) {
        etat.className = 'etat etat-retard';
        etat.textContent = 'En retard';
        ligne.classList.add('ligne-retard');
    }
});
