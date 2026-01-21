using System;

public class Pojazd
{
    public string NrRej { get; set; }
    public string Marka { get; set; }
    public string Model { get; set; }
    public int RokProdukcji { get; set; }
    public DateTime DataPrzegladu { get; set; }
    public string Wlasciciel { get; set; }

    public Pojazd(string nrRej, string marka, string model, int rokProdukcji, DateTime dataPrzegladu, string wlasciciel)
    {
        NrRej = nrRej;
        Marka = marka;
        Model = model;
        RokProdukcji = rokProdukcji;
        DataPrzegladu = dataPrzegladu;
        Wlasciciel = wlasciciel;
    }
}
