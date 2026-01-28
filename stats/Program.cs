static double[] ChargerTableau(int nbr, double valSup)
{
    double[] tNotes = new double[nbr];

    for (int i = 0; i <tNotes.Length; i++)
    {
        tNotes[i] = Math.Abs((int)(Math.Cos(i + 1.0f)*1000))% valSup;
    }

    return tNotes;
}
static void affichertableau(double[] tNotes)
{
    for (int i = 0; i < tNotes.Length; i++)
    {
        Console.WriteLine(tNotes[i]);
    }
}
    
