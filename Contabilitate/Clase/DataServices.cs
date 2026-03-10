using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.Linq;

namespace Contabilitate
{
    public class XmlDataService : IDataService
    {
        public void Export(string path, Tranzactie tranzactie)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                new XmlSerializer(typeof(Tranzactie)).Serialize(writer, tranzactie);
            }
        }

        public List<Tranzactie> Import(string path)
        {
            using (FileStream fs = File.OpenRead(path))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Tranzactie));
                return new List<Tranzactie> { (Tranzactie)serializer.Deserialize(fs) };
            }
        }
    }

    public class BinaryDataService : IDataService
    {
        public void Export(string path, Tranzactie tranzactie)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                new BinaryFormatter().Serialize(fs, tranzactie);
            }
        }

        public List<Tranzactie> Import(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return new List<Tranzactie> { (Tranzactie)formatter.Deserialize(fs) };
            }
        }
    }

    public class CsvDataService : IDataService
    {
        public void Export(string path, Tranzactie t)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine("Cod,Data,Suma,Descriere,Tip,Status,Cont Debit,Cont Credit,Numar Document,Observatii");
                writer.WriteLine($"{t.CodTranzactie},{t.DataTranzactie:dd/MM/yyyy},{t.Suma},{t.Descriere}," +
                                 $"{t.TipTranzactie},{t.StatusTranzactie},{t.ContDebit?.DenumireCont ?? "N/A"}," +
                                 $"{t.ContCredit?.DenumireCont ?? "N/A"},{t.NumarDocument ?? "N/A"},{t.Observatii ?? "N/A"}");
            }
        }

        public List<Tranzactie> Import(string path)
        {
            List<Tranzactie> transactions = new List<Tranzactie>();
            using (StreamReader reader = new StreamReader(path))
            {
                reader.ReadLine(); // Skip header
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');
                    if (values.Length >= 10)
                    {
                        // Simplified import - in a real app, you'd map back to account objects
                        transactions.Add(new Tranzactie
                        {
                            CodTranzactie = int.Parse(values[0]),
                            DataTranzactie = DateTime.ParseExact(values[1], "dd/MM/yyyy", null),
                            Suma = decimal.Parse(values[2]),
                            Descriere = values[3],
                            NumarDocument = values[8],
                            Observatii = values[9]
                        });
                    }
                }
            }
            return transactions;
        }
    }
}
