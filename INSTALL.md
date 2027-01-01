# Installing and removing Concert of Nations

**Version 0.16.63**

## Check compatibility

* Use the Windows Steam edition of HUMANKIND 1.0.31.4851 in offline single-player. Multiplayer is unsupported. Before joining an online game, close HUMANKIND and use a separate profile without Concert.dll.
* Use an [official BepInEx Windows x64 package](https://github.com/BepInEx/BepInEx/releases). Concert recognises **5.4.21.0, 5.4.22.0, 5.4.23.2, 5.4.23.3, 5.4.23.4, 5.4.23.5 and 5.4.23.6** with the included HarmonyX 2.9.0. These combinations passed offline file and API checks. In-game verification is pending.
* If you already have a listed package, update only Concert.dll. Keep the loader and other plugins in place. Do not mix core files from different packages. BepInEx 6, custom builds and standalone Harmony replacements are outside this compatibility list.
* For the International Fund, collective sanctions and crisis votes, enable **Together We Rule** and the Congress of Humankind. Wait for Congress votes to unlock. Fund membership also requires the Industrial Era.

## First campaign

1. Check the ZIP against its published SHA-256 checksum.
2. Place one copy of `Concert.dll` at `BepInEx/plugins/Concert/Concert.dll` in the HUMANKIND folder.
3. Start HUMANKIND from Steam. In a new single-player game, open **Concert** and choose a preset or change a setting. Check *Sanctions and crises* before you start. If you lose a crisis vote with this option enabled, you have two full turns to respond. After that, Concert accepts the demands on your behalf if the game allows it.
4. Press **F8** during your turn to open Concert. Agreements are stored in the campaign save.

## Problems and removal

If Concert is missing, check the BepInEx log for a single successful `CONCERT INIT` entry. For `CONCERT INIT ERROR`, check the named library against the required version. Stop if files differ or a save is rejected. Keep the last working save intact. See [security and reporting](SECURITY.md).

To remove Concert, exit the game, wait for sync and move only the added Concert DLL outside the plugins tree. Restore any settings you changed. Keep BepInEx and other plugins in place. Resume a backup made before activation with its original setup. Removing the plugin cannot undo payments, agreements or world changes. Continuing a modified save without Concert is unverified.

# Installer et retirer Concert des nations

**Version 0.16.63**

## Vérifier la compatibilité

* Utilisez HUMANKIND 1.0.31.4851 pour Windows sur Steam, en solo hors ligne. Le multijoueur est exclu. Avant de rejoindre une partie en ligne, fermez HUMANKIND et utilisez un profil distinct sans Concert.dll.
* Utilisez une [distribution officielle de BepInEx pour Windows x64](https://github.com/BepInEx/BepInEx/releases). Concert reconnaît les versions **5.4.21.0, 5.4.22.0, 5.4.23.2, 5.4.23.3, 5.4.23.4, 5.4.23.5 et 5.4.23.6** avec HarmonyX 2.9.0 fourni. Les contrôles hors jeu des fichiers et des interfaces de programmation ont réussi. Les essais en jeu restent à faire.
* Si vous avez déjà une de ces versions, remplacez uniquement Concert.dll. Conservez votre chargeur et les autres modules. Ne mélangez pas les fichiers de différentes distributions. BepInEx 6, les compilations personnalisées et les remplacements isolés de Harmony ne sont pas couverts.
* Pour le Fonds international, les sanctions collectives et les votes de crise, activez **Together We Rule** et le Congrès de l’Humanité. Attendez l’ouverture des votes au Congrès. L’adhésion au Fonds exige aussi d’avoir atteint l’ère industrielle.

## Première campagne

1. Vérifiez que l’empreinte SHA-256 du ZIP correspond à celle publiée.
2. Placez une seule copie de `Concert.dll` dans le dossier du jeu, sous `BepInEx/plugins/Concert/Concert.dll`.
3. Lancez HUMANKIND depuis Steam. Dans une nouvelle partie solo, ouvrez **Concert** et choisissez un profil ou modifiez une option. Vérifiez *Sanctions et crises* avant de commencer. Si cette option est active et que vous perdez un vote de crise, vous avez deux tours complets pour répondre. Passé ce délai, Concert accepte les exigences en votre nom si le jeu le permet.
4. Pendant votre tour, appuyez sur **F8** pour ouvrir Concert. Les accords sont enregistrés dans la sauvegarde de la campagne.

## Incidents et retrait

Si Concert manque, cherchez dans le journal BepInEx une seule entrée `CONCERT INIT` confirmant le chargement. En cas de `CONCERT INIT ERROR`, vérifiez la version de la bibliothèque indiquée. Si les fichiers diffèrent ou qu’une sauvegarde est refusée, arrêtez-vous et gardez la dernière sauvegarde fonctionnelle intacte. Consultez les [conseils de sécurité et de signalement](SECURITY.md).

Pour retirer Concert, fermez le jeu, attendez la fin de la synchronisation et déplacez uniquement la DLL de Concert ajoutée hors du dossier des plugins. Rétablissez les réglages que vous avez modifiés. Conservez BepInEx et les autres plugins. Reprenez une sauvegarde antérieure à l’activation avec sa configuration d’origine. Le retrait du plugin n’annule ni les paiements, ni les accords, ni les changements dans la partie. La reprise sans Concert d’une partie modifiée reste à vérifier.
