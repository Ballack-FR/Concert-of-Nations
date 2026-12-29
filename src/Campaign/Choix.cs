using System;

namespace Concert {
    static class Choix125 {
        static int Language=>Math.Max(0,Array.IndexOf(L.Languages,L.Code));
        static readonly string[] pending={
            "Facultatif","Optional","Optional","Opcional","Facoltativo","Opcional",
            "Opcjonalnie","По желанию","İsteğe bağlı","선택 사항","可选","可選"
        };
        static readonly string[] instruction={
            "Choisissez un profil ou modifiez une option.",
            "Choose a preset or change a setting.",
            "Wähle ein Profil oder ändere eine Option.",
            "Elige un perfil o cambia una opción.",
            "Scegli un profilo o cambia un’opzione.",
            "Escolha um perfil ou mude uma opção.",
            "Wybierz profil lub zmień ustawienie.",
            "Выберите профиль или измените настройку.",
            "Bir profil seçin veya bir ayarı değiştirin.",
            "프로필을 선택하거나 설정을 변경하세요.",
            "请选择预设或修改选项。",
            "請選擇預設或變更選項。"
        };
        static readonly string[] startHelp={
            "Votre choix s’appliquera à tous les empires au lancement de la partie. Si vous ne faites aucun choix, vous pourrez activer Concert plus tard.",
            "Your choice applies to every empire when the game starts. If you skip this step, you can activate Concert later.",
            "Deine Auswahl gilt ab Spielbeginn für alle Reiche. Wählst du nichts aus, kannst du Concert später aktivieren.",
            "Lo que elijas se aplicará a todos los imperios al empezar la partida. Si no eliges nada, podrás activar Concert más tarde.",
            "La tua scelta si applicherà a tutti gli imperi a inizio partita. Se non scegli nulla, potrai attivare Concert più tardi.",
            "Sua escolha valerá para todos os impérios no início da partida. Se não escolher nada, você poderá ativar o Concert mais tarde.",
            "Po rozpoczęciu gry wybór obejmie wszystkie imperia. Jeśli nic nie wybierzesz, możesz włączyć Concert później.",
            "С начала игры ваш выбор будет действовать для всех империй. Если ничего не выбрать, Concert можно будет включить позже.",
            "Seçiminiz oyun başladığında tüm imparatorluklar için geçerli olur. Seçim yapmazsanız Concert’i daha sonra etkinleştirebilirsiniz.",
            "선택한 설정은 게임 시작 시 모든 제국에 적용됩니다. 지금 선택하지 않아도 나중에 Concert를 활성화할 수 있습니다.",
            "游戏开始时，你的选择将对所有帝国生效。如果现在不选择，仍可在游戏中启用 Concert。",
            "遊戲開始時，你的選擇將對所有帝國生效。現在不選擇，仍可在遊戲中啟用 Concert。"
        };
        static readonly string[] proposed={
            "Activer ces options pour tous les empires ?","Enable these settings for all empires?","Diese Optionen für alle Reiche aktivieren?",
            "¿Activar estas opciones para todos los imperios?","Attivare queste opzioni per tutti gli imperi?","Ativar estas opções para todos os impérios?",
            "Włączyć te opcje dla wszystkich imperiów?","Включить эти настройки для всех империй?","Bu seçenekler tüm imparatorluklar için etkinleştirilsin mi?",
            "모든 제국에 이 설정을 적용할까요?","为所有帝国启用以下选项吗？","要為所有帝國啟用以下選項嗎？"
        };
        static readonly string[] manual={
            "Vous répondrez vous-même aux crises. Concert ne proposera pas de sanctions au Congrès.",
            "You will respond to crises yourself. Concert will not offer sanctions in Congress.",
            "Du reagierst selbst auf Krisen. Concert bietet im Kongress keine Sanktionen an.",
            "Responderás a las crisis por tu cuenta. Concert no ofrecerá sanciones en el Congreso.",
            "Risponderai direttamente alle crisi. Concert non proporrà sanzioni al Congresso.",
            "Você responderá às crises por conta própria. O Concert não oferecerá sanções no Congresso.",
            "Będziesz samodzielnie reagować na kryzysy. Concert nie udostępni sankcji w Kongresie.",
            "Вы сами будете реагировать на кризисы. Concert не будет предлагать санкции в Конгрессе.",
            "Krizlere kendiniz yanıt verirsiniz. Concert, Kongre’de yaptırım seçeneği sunmaz.",
            "위기에 직접 대응합니다. Concert의 의회 제재 기능이 꺼집니다.",
            "你需要自己应对危机。Concert 不会在议会中提供制裁选项。",
            "你需要自行回應危機。Concert 不會在議會中提供制裁選項。"
        };
        static readonly string[] civil={
            "Aéroports civils","Civil airports","Zivilflughäfen","Aeropuertos civiles","Aeroporti civili","Aeroportos civis",
            "Lotniska cywilne","Гражданские аэропорты","Sivil havalimanları","민간 공항","民用机场","民用機場"
        };
        static readonly string[] congress={
            "Sanctions et crises","Sanctions and crises","Sanktionen und Krisen","Sanciones y crisis","Sanzioni e crisi","Sanções e crises",
            "Sankcje i kryzysy","Санкции и кризисы","Yaptırımlar ve krizler","제재 및 위기","制裁与危机","制裁與危機"
        };
        static readonly string[] incompatible={
            "Concert ne peut pas reprendre cette partie. Conservez l’original et ouvrez-le avec sa version de Concert (0.16.43 pour les garnisons).",
            "Concert cannot resume this save. Keep the original and open it with its version of Concert (0.16.43 for garrisons).",
            "Concert kann diesen Spielstand nicht laden. Bewahre das Original auf und öffne es mit der ursprünglichen Version (0.16.43 für Garnisonen).",
            "Concert no puede reanudar esta partida. Guarda el original y ábrelo con su versión de Concert (0.16.43 para guarniciones).",
            "Concert non può riprendere la partita. Conserva l’originale e aprilo con la versione iniziale di Concert (0.16.43 per le guarnigioni).",
            "O Concert não pode retomar a partida. Guarde o original e abra-o com a versão usada antes (0.16.43 para guarnições).",
            "Concert nie może wznowić gry. Zachowaj oryginał i otwórz go w pierwotnej wersji Concert (0.16.43 dla garnizonów).",
            "Не удалось продолжить игру. Сохраните оригинал и откройте его в исходной версии Concert (0.16.43 для гарнизонов).",
            "Concert bu kaydı sürdüremiyor. İlk kaydı saklayın ve önceki Concert sürümüyle açın (garnizonlar için 0.16.43).",
            "이 저장 파일은 불러올 수 없습니다. 원본을 보관하고 당시의 Concert 버전으로 여세요. 주둔군은 0.16.43가 필요합니다.",
            "Concert 无法继续此存档。请保留原件，使用原来的 Concert 版本打开（驻军需 0.16.43）。",
            "Concert 無法繼續此存檔。請保留原件，使用原來的 Concert 版本開啟（駐軍需 0.16.43）。"
        };
        internal static string Pending=>pending[Language];
        internal static string Instruction=>instruction[Language];
        internal static string StartHelp=>startHelp[Language];
        internal static string Proposed=>proposed[Language];
        internal static string Manual=>manual[Language];
        internal static string Separator=>L.Code.StartsWith("zh",StringComparison.Ordinal)?"、":", ";
        internal static string Scope=>Language==0?
            "Ces règles s’appliquent à tous les empires jusqu’à la fin de la partie. Les options du jeu restent prioritaires.":L.F("LbScope");
        internal static string Congress=>congress[Language];
        internal static string Incompatible=>incompatible[Language];
        internal static string Summary(int count){
            if(Language==0)return count+(count>1?" options sur ":" option sur ")+Salon110.Flags.Length;
            var effectifs=new[]{"{0} sur {1}","{0} of {1} options enabled","{0} von {1} Optionen aktiv",
                "{0} de {1} opciones activadas","{0} opzioni attive su {1}","{0} de {1} opções ativas",
                "Włączono {0} z {1} opcji","Включено {0} из {1}","{1} seçenekten {0} tanesi etkin",
                "{1}개 중 {0}개 활성화","已启用 {1} 项中的 {0} 项","已啟用 {1} 項中的 {0} 項"};
            return String.Format(effectifs[Language],count,Salon110.Flags.Length);
        }
        internal static string Label(int i){
            switch(Salon110.Flags[i]){
                case Modules109.Airports:return civil[Language];
                case Modules109.Congress:return Congress;
                default:return L.F(Salon110.Labels[i]);
            }
        }
        internal static string Hint(int i){
            string hint=L.F(Salon110.Hints[i]);
            switch(Salon110.Flags[i]){
                case Modules109.Congress:return hint+"\n"+L.F("RulingIntro15");
                case Modules109.Credit:
                    // Seule la deuxième phrase évoquait le marché retiré.
                    int end=hint.IndexOfAny(new[]{'.','。'});
                    return end<0?hint:hint.Substring(0,end+1);
                default:return hint;
            }
        }
    }
}
