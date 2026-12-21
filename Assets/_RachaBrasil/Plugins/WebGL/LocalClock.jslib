// Hora do relógio de quem está jogando (no navegador o C# só sabe a hora UTC).
mergeInto(LibraryManager.library, {
  RachaLocalHour: function () {
    return new Date().getHours();
  }
});
