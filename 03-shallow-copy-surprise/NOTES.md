# Notater

- TODO: Hva skjer med selve listen?
- TODO: Hva skjer med objektene i listen?

---

.RemoveAt endrer listens interne array.
Siden listen i objectet og klassen er distinkte kontainere vil ikke en endring I en føre til en endring i den andre.

På den andre siden, .Name endrer objektet som referansen peker til. Begge kontainerne inneholder referanser til det samme objektet, så en endring i en reflekteres i begge kontainerene.