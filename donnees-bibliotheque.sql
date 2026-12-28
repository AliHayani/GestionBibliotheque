-- Donnees de GestionBibliotheque. A lancer apres "dotnet ef database update", sur une base vide.
USE GestionBibliothequeDB;
-- Obligatoire pour l'index filtre de Emprunts (sqlcmd le met a OFF).
SET QUOTED_IDENTIFIER ON;
GO
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM Livres) OR EXISTS (SELECT 1 FROM Etudiants)
    THROW 50000, N'La base contient deja des donnees : rien n''a ete ajoute.', 1;
BEGIN TRANSACTION;
SET IDENTITY_INSERT [Livres] ON;
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (1, N'Clean Code', N'Robert C. Martin', N'9780132350884', 1, 2008);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (2, N'Introduction to Algorithms', N'Thomas H. Cormen', N'9780262033848', 1, 2009);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (3, N'Design Patterns', N'Erich Gamma', N'9780201633610', 1, 1994);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (4, N'Calculus: Early Transcendentals', N'James Stewart', N'9781285741550', 2, 2015);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (5, N'A Brief History of Time', N'Stephen Hawking', N'9780553380163', 3, 1998);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (6, N'The Lean Startup', N'Eric Ries', N'9780307887894', 4, 2011);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (7, N'English Grammar in Use', N'Raymond Murphy', N'9780521189064', 5, 2012);
INSERT INTO [Livres] ([Id], [Titre], [Auteur], [Isbn], [Categorie], [Annee]) VALUES (8, N'L''Étranger', N'Albert Camus', N'9782070360024', 6, 1972);
SET IDENTITY_INSERT [Livres] OFF;
SET IDENTITY_INSERT [Etudiants] ON;
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (1, N'Hayani Mounir', N'Ali', N'ali.hayani@example.com');
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (2, N'Hayani Mounir', N'Youssef', N'youssef.hayani@example.com');
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (3, N'Mountassir', N'Ahmed', N'ahmed.mountassir@example.com');
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (4, N'Hanine', N'Mostafa', N'mostafa.hanine@example.com');
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (5, N'Assrar', N'Rayane', N'rayane.assrar@example.com');
INSERT INTO [Etudiants] ([Id], [Nom], [Prenom], [Email]) VALUES (6, N'Anwar', N'Reda', N'reda.anwar@example.com');
SET IDENTITY_INSERT [Etudiants] OFF;
SET IDENTITY_INSERT [Exemplaires] ON;
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (1, N'EX-001', 1);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (2, N'EX-002', 1);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (3, N'EX-003', 2);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (4, N'EX-004', 2);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (5, N'EX-005', 3);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (6, N'EX-006', 4);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (7, N'EX-007', 4);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (8, N'EX-008', 5);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (9, N'EX-009', 6);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (10, N'EX-010', 7);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (11, N'EX-011', 7);
INSERT INTO [Exemplaires] ([Id], [Code], [LivreId]) VALUES (12, N'EX-012', 8);
SET IDENTITY_INSERT [Exemplaires] OFF;
SET IDENTITY_INSERT [Emprunts] ON;
INSERT INTO [Emprunts] ([Id], [EtudiantId], [ExemplaireId], [DateEmprunt], [DateLimite], [DateRetour]) VALUES (1, 2, 1, '2026-12-28T00:00:00.0000000', '2027-01-11T00:00:00.0000000', NULL);
INSERT INTO [Emprunts] ([Id], [EtudiantId], [ExemplaireId], [DateEmprunt], [DateLimite], [DateRetour]) VALUES (2, 3, 6, '2026-12-28T00:00:00.0000000', '2027-01-11T00:00:00.0000000', NULL);
INSERT INTO [Emprunts] ([Id], [EtudiantId], [ExemplaireId], [DateEmprunt], [DateLimite], [DateRetour]) VALUES (3, 6, 10, '2026-12-28T00:00:00.0000000', '2027-01-11T00:00:00.0000000', '2026-12-28T00:00:00.0000000');
SET IDENTITY_INSERT [Emprunts] OFF;
COMMIT;
