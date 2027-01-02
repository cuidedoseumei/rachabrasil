// Hora do relógio de quem está jogando (no navegador o C# só sabe a hora UTC).
mergeInto(LibraryManager.library, {
  RachaLocalHour: function () {
    return new Date().getHours();
  },
  // Dias desde 1/1/1970 na data local (desafios do dia).
  RachaLocalDay: function () {
    var now = new Date();
    return Math.floor((now.getTime() - now.getTimezoneOffset() * 60000) / 86400000);
  }
});
