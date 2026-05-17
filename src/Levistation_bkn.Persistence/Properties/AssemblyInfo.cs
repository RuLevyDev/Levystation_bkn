using System.Runtime.CompilerServices;

// Permite que el proyecto de tests acceda
// a tipos y miembros internal de Persistence.
//
// Muy Ãºtil para:
// - testing de repositories
// - testing de DbContext
// - factories internas
// - helpers internos
// - configuraciÃ³n EF Core
//
// Sin exponer esas implementaciones pÃºblicamente
// al resto de ensamblados de producciÃ³n.
[assembly: InternalsVisibleTo("Levistation_bkn.ImplementationTests")]
