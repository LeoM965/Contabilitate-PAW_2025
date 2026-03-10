using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Contabilitate
{
    [Serializable]
    public enum TipCont
    {
        Activ,
        Pasiv,
        Venituri,
        Cheltuieli,
        Capitaluri
    }

    [Serializable]
    public enum StatusCont
    {
        Activ,
        Inactiv,
        Suspendat
    }

    [Serializable]
    public class Cont
    {
        public int CodCont { get; set; }
        public string DenumireCont { get; set; }
        public decimal SoldInitial { get; set; }
        public decimal SoldCurent { get; set; }
        public TipCont TipCont { get; set; }
        public StatusCont StatusCont { get; set; }
        public DateTime DataCreare { get; }
        public DateTime DataUltimeiModificari { get; set; }
        public List<Tranzactie> Tranzactii { get; } = new List<Tranzactie>();

        // For serialization
        public Cont() { }

        public Cont(int codCont, string denumireCont, decimal soldInitial, TipCont tipCont)
        {
            Validate(codCont, denumireCont, soldInitial);

            CodCont = codCont;
            DenumireCont = denumireCont.Trim();
            SoldInitial = soldInitial;
            SoldCurent = soldInitial;
            TipCont = tipCont;
            StatusCont = StatusCont.Activ;
            DataCreare = DateTime.Now;
            DataUltimeiModificari = DateTime.Now;
        }

        public Cont(int codCont, string denumireCont, decimal soldInitial, decimal soldCurent,
            TipCont tipCont, StatusCont statusCont, DateTime dataCreare, DateTime dataUltimeiModificari)
        {
            Validate(codCont, denumireCont, soldInitial);

            CodCont = codCont;
            DenumireCont = denumireCont.Trim();
            SoldInitial = soldInitial;
            SoldCurent = soldCurent;
            TipCont = tipCont;
            StatusCont = statusCont;
            DataCreare = dataCreare;
            DataUltimeiModificari = dataUltimeiModificari;
        }

        private void Validate(int codCont, string denumireCont, decimal soldInitial)
        {
            if (codCont <= 0)
                throw new ArgumentException("Codul contului trebuie să fie pozitiv.");
            if (codCont.ToString().Length < 3 || codCont.ToString().Length > 8)
                throw new ArgumentException("Codul contului trebuie să aibă între 3 și 8 cifre.");
            if (string.IsNullOrWhiteSpace(denumireCont))
                throw new ArgumentException("Denumirea contului nu poate fi goală.");
            if (denumireCont.Length < 3 || denumireCont.Length > 100)
                throw new ArgumentException("Denumirea contului trebuie să aibă între 3 și 100 de caractere.");
            if (soldInitial < 0)
                throw new ArgumentException("Soldul inițial nu poate fi negativ.");
        }

        public override string ToString() => $"Cont {CodCont} - {DenumireCont} | Sold: {SoldCurent:C} | Tip {TipCont}";
    }
}