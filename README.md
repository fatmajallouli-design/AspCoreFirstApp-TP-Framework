# AspCoreFirstApp — TP Frameworks de développement (ASP.NET Core MVC)

Fatma Jallouli — GL3, groupe 2 — INSAT

Application de location de films : catalogue (films, genres), locations (clients, abonnements) et avis (MongoDB).

## Versions des TP

| TP | Où le trouver |
|----|---------------|
| TP1, TP2, TP3 (validés en classe) | tag `TP3` |
| TP4 (architecture en couches, LINQ, Identity) | branche `master` |

## Prérequis

- Visual Studio 2026 (charge de travail « Développement web et ASP.NET ») ou le SDK .NET 10
- SQL Server LocalDB (installé avec Visual Studio)
- MongoDB en local sur `mongodb://localhost:27017`



## Organisation du code

```
Controllers/   contrôleurs MVC
Models/        entités
ViewModels/    modèles pour les vues
Data/          ApplicationDbContext (catalogue), RentalDbContext (locations), Seed/genres.json
Repositories/  IGenericRepository<T>, GenericRepository<T>, repositories spécifiques
Services/      logique métier
Migrations/    Catalog/ et Rental/ (une migration par contexte)
Views/
```

Règle de dépendance (TP4) : Controller → Service → Repository → DbContext.
