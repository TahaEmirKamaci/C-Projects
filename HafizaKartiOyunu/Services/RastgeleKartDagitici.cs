using HafizaKartiOyunu.Interfaces;
using HafizaKartiOyunu.Models;

namespace HafizaKartiOyunu.Services;

public class RastgeleKartDagitici : IKartDagitici
{
    private static readonly char[] Semboller = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H'];
    private readonly Random _random;

    public RastgeleKartDagitici(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public IReadOnlyList<Kart> KartlariOlustur()
    {
        var havuz = new List<char>(Semboller.Length * 2);
        foreach (char sembol in Semboller)
        {
            havuz.Add(sembol);
            havuz.Add(sembol);
        }

        // Fisher-Yates karıştırma
        for (int i = havuz.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (havuz[i], havuz[j]) = (havuz[j], havuz[i]);
        }

        var kartlar = new List<Kart>(havuz.Count);
        for (int i = 0; i < havuz.Count; i++)
        {
            kartlar.Add(new Kart(i + 1, havuz[i]));
        }

        return kartlar;
    }
}
