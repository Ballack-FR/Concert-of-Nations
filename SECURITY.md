# Security and saved games

Concert runs inside HUMANKIND as a BepInEx plugin. It checks library fingerprints before applying HarmonyX patches in memory. Those checks detect differences in the expected libraries. They do not authenticate the plugin itself. Use a trusted source and check the package against the published checksum before loading it.

## What changes

* BepInEx manages plugin preferences and diagnostic logs. Concert uses local dialogue rules and requires no separate dialogue service.
* Concert can change treasuries, trade and diplomatic decisions. Campaign options and the agreement ledger are stored inside saved games. The ledger may contain confidential votes.
* Keep original saves, settings and a copy of the matching plugin outside synced folders. Treat a game update or plugin update as a compatibility change.

## If something goes wrong

Stop playing if payments appear twice, a save fails validation or the plugin reports a suspended ledger. Keep the affected copy and the last working backup separate. If your security software flags a file, leave it quarantined. See [removal and recovery](INSTALL.md).

For general help, give the game, loader and Concert versions, enabled expansions, relevant settings, turn number, steps and expected and actual results. Keep full logs, saves, screenshots, account details and file paths private. For suspected security issues, use a private reporting option on the distribution platform if available. If no private option is listed, request one without posting sensitive details.

# Sécurité et sauvegardes

Concert s’exécute dans HUMANKIND via BepInEx. Il vérifie les empreintes des bibliothèques avant d’appliquer les modifications HarmonyX en mémoire. Ce contrôle détecte des écarts dans les bibliothèques attendues. Il ne garantit pas l’origine du plugin. Utilisez une source de confiance et comparez le paquet à l’empreinte publiée avant de le charger.

## Ce qui change

* BepInEx gère les préférences du plugin et les journaux de diagnostic. Le dialogue de cette version repose sur des règles locales et fonctionne sans service supplémentaire.
* Concert peut modifier les trésoreries, les échanges et les décisions diplomatiques. Les options de la campagne et le registre des accords sont intégrés aux sauvegardes. Le registre peut contenir des votes confidentiels.
* Conservez les parties d’origine, les réglages et une copie du plugin correspondant hors des dossiers synchronisés. Vérifiez la compatibilité après une mise à jour du jeu ou du plugin.

## En cas d’incident

Interrompez la partie en cas de double paiement, de sauvegarde refusée ou de suspension des règlements. Gardez séparément la copie concernée et la dernière sauvegarde fonctionnelle. Si votre logiciel de sécurité signale un fichier, laissez-le en quarantaine. Consultez la [procédure de retrait et de reprise](INSTALL.md).

Pour une demande d’aide, indiquez les versions du jeu, du chargeur et de Concert, les extensions actives, les réglages utiles, le tour, les étapes, le résultat attendu et le résultat obtenu. Gardez confidentiels les journaux complets, les parties, les captures, les comptes et les chemins de fichiers. Si vous soupçonnez un problème de sécurité, utilisez le signalement privé de la plateforme de diffusion lorsqu’il existe. À défaut, demandez un canal confidentiel sans publier de détail sensible.
