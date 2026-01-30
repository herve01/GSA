
namespace GSA.Model
{
    public enum TypeEtablissement
    {
        Ecole,
        Lycée,
        Collège,
        Institut,
        Groupe,
        Complexe
    }

    public enum Sex
    {
        Masculin,
        Féminin
    }

    public enum Jour
    {
        Lundi,
        Mardi,
        Mercredi,
        Jeudi,
        Vendredi,
        Samedi
    }

    public enum EvaluationGrade
    {
        E,
        TB,
        B,
        AB,
        ME,
        MA
    }

    public class EnumConverter
    {
        public static EvaluationGrade ToEvaluationGrade(string grade)
        {
            switch (grade)
            {
                case "TB":
                    return EvaluationGrade.TB;
                case "B":
                    return EvaluationGrade.B;
                case "E":
                    return EvaluationGrade.E;
                case "AB":
                    return EvaluationGrade.AB;
                case "ME":
                    return EvaluationGrade.ME;
                default:
                    return EvaluationGrade.B;
            }
        }


    }


    public enum ModePointage
    {
        Utilisateur,
        Empreinte,
        QrCode,
        SmartCard,
        RFID,
        FaceID
    }

}
