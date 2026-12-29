using System;
using static Concert.LibelleGarantie31;

namespace Concert {
    static class Soutien136 {
        internal static string SansMandat=>Choix(
            "Aucun pacte ni garantie ne couvre ce front. L’accord doit précéder une attaque contre votre partenaire.",
            "No pact or guarantee covers this front. The agreement must predate an attack on your partner.",
            "Kein Pakt und keine Garantie decken diese Front. Das Abkommen muss vor einem Angriff auf Euren Partner gelten.",
            "Ningún pacto ni garantía cubre este frente. El acuerdo debe ser anterior a un ataque contra tu socio.",
            "Nessun patto o garanzia copre questo fronte. L’accordo deve precedere un attacco contro il tuo partner.",
            "Nenhum pacto ou garantia cobre esta frente. O acordo deve anteceder um ataque contra seu parceiro.",
            "Żaden pakt ani gwarancja nie obejmuje tego frontu. Umowa musi poprzedzać atak na twojego partnera.",
            "На этом фронте не действует ни пакт, ни гарантия. Соглашение должно вступить в силу до нападения на вашего партнёра.",
            "Bu cepheyi kapsayan bir pakt veya güvence yok. Anlaşma ortağına yapılan saldırıdan önce yürürlüğe girmiş olmalı.",
            "이 전선에는 적용되는 조약이나 보장이 없습니다. 상대국이 공격받기 전에 협정이 발효되어야 합니다.",
            "没有条约或保障涵盖此战线。协议须在伙伴遭受攻击前生效。",
            "沒有條約或保障涵蓋此戰線。協議須在夥伴遭受攻擊前生效。");
        internal static string Accord=>Choix(
            "Le bénéficiaire doit accepter. Cette aide ne déclenche aucune guerre.",
            "The recipient must accept. This aid does not start a war.",
            "Der Empfänger muss zustimmen. Diese Hilfe löst keinen Krieg aus.",
            "El beneficiario debe aceptar. Esta ayuda no desencadena una guerra.",
            "Il beneficiario deve accettare. Questo aiuto non scatena una guerra.",
            "O beneficiário precisa aceitar. Esta ajuda não provoca uma guerra.",
            "Odbiorca musi wyrazić zgodę. Ta pomoc nie wywołuje wojny.",
            "Получатель должен согласиться. Эта помощь не влечёт за собой войну.",
            "Alıcı kabul etmeli. Bu yardım savaşa yol açmaz.",
            "수혜국의 동의가 필요합니다. 이 지원으로 전쟁이 시작되지는 않습니다.",
            "受援方须接受提议。这项援助不会引发战争。","受援方須接受提議。這項援助不會引發戰爭。");
    }

    // Un avenant peut remplacer la fiche visible. La racine reste l’appel de la garantie.
    readonly struct PositionAppel136 {
        readonly int partie, siege, racine;
        internal PositionAppel136(Panel p, Appeal a){
            partie=p.Generation; siege=p.Who; racine=p.Racines136[a.Id];
        }
        internal int Rang(Panel p, Appeal[] appels){
            if(partie!=p.Generation || siege!=p.Who || racine==0)return 0;
            int id=racine;
            return Math.Max(0,Array.FindIndex(appels,a=>p.Racines136[a.Id]==id));
        }
    }
}
