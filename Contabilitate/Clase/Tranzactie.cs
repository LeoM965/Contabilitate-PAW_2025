using System;
using System.Xml.Serialization;

namespace Contabilitate
{
    [Serializable]
    public enum TipTranzactie
    {
        Incasare,
        Plata,
        Transfer,
        Ajustare,
        Inchidere,
        Deschidere
    }

    [Serializable]
    public enum StatusTranzactie
    {
        Inregistrata,
        Confirmata,
        Anulata,
        Suspendata
    }

    [Serializable]
    public class Tranzactie
    {
        public int CodTranzactie { get; set; }
        public DateTime DataTranzactie { get; set; }
        public decimal Suma { get; set; }
        public string Descriere { get; set; }
        public Cont ContDebit { get; set; }
        public Cont ContCredit { get; set; }
        public TipTranzactie TipTranzactie { get; set; }
        public StatusTranzactie StatusTranzactie { get; set; }
        public string NumarDocument { get; set; }
        [XmlIgnore]
        public DateTime DataCreare { get; set; }
        public DateTime DataUltimeiModificari { get; set; }
        [XmlIgnore]
        public string UtilizatorCreare { get; set; }
        public string Observatii { get; set; }

        [XmlIgnore]
        public decimal Debit => ContDebit != null ? Suma : 0;
        [XmlIgnore]
        public decimal Credit => ContCredit != null ? Suma : 0;
        [XmlIgnore]
        public bool EsteAnulata => StatusTranzactie == StatusTranzactie.Anulata;

        public Tranzactie()
        {
            DataCreare = DateTime.Now;
            DataUltimeiModificari = DateTime.Now;
            UtilizatorCreare = Environment.UserName;
            StatusTranzactie = StatusTranzactie.Inregistrata;
            TipTranzactie = TipTranzactie.Transfer;
            Suma = 0;
            Descriere = "Tranzactie implicita";
            NumarDocument = null;
            Observatii = string.Empty;
        }

        public Tranzactie(
            int codTranzactie,
            DateTime dataTranzactie,
            decimal suma,
            string descriere,
            Cont contDebit,
            Cont contCredit,
            TipTranzactie tipTranzactie,
            StatusTranzactie statusTranzactie,
            string numarDocument = null,
            string observatii = null)
        {
            DataCreare = DateTime.Now;
            DataUltimeiModificari = DateTime.Now;
            UtilizatorCreare = Environment.UserName;

            CodTranzactie = codTranzactie;
            DataTranzactie = dataTranzactie;
            Suma = suma;
            Descriere = descriere.Trim();
            ContDebit = contDebit;
            ContCredit = contCredit;
            TipTranzactie = tipTranzactie;
            StatusTranzactie = statusTranzactie;
            NumarDocument = numarDocument?.Trim();
            Observatii = observatii?.Trim();
        }

        public Tranzactie(
            int codTranzactie,
            DateTime dataTranzactie,
            decimal suma,
            string descriere,
            Cont contDebit,
            Cont contCredit,
            TipTranzactie tipTranzactie,
            StatusTranzactie statusTranzactie,
            string numarDocument,
            DateTime dataCreare,
            DateTime dataUltimeiModificari,
            string utilizatorCreare,
            string observatii)
        {
            CodTranzactie = codTranzactie;
            DataTranzactie = dataTranzactie;
            Suma = suma;
            Descriere = descriere.Trim();
            ContDebit = contDebit;
            ContCredit = contCredit;
            TipTranzactie = tipTranzactie;
            StatusTranzactie = statusTranzactie;
            NumarDocument = numarDocument?.Trim();
            Observatii = observatii?.Trim();

            DataCreare = dataCreare;
            DataUltimeiModificari = dataUltimeiModificari;
            UtilizatorCreare = utilizatorCreare;
        }


    }
}