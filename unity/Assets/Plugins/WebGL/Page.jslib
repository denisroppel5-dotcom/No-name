mergeInto(LibraryManager.library, {
  // Sichere Ränder des iPhones (Notch oben, Home-Balken unten) als Anteil der Bildschirmhöhe.
  NoNameSafeTop: function () { return (window.nnSafe && window.nnSafe.top) || 0; },
  NoNameSafeBottom: function () { return (window.nnSafe && window.nnSafe.bottom) || 0; },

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
