mergeInto(LibraryManager.library, {
  // Meldet dem Spiel, wenn die Seite unsichtbar wird (App-Wechsel auf dem iPhone).
  NoNameWatchVisibility: function (namePtr) {
    var name = UTF8ToString(namePtr);
    document.addEventListener("visibilitychange", function () {
      if (document.hidden && window.unityInstance) {
        window.unityInstance.SendMessage(name, "OnPageHidden", "");
      }
    });
  }
});
