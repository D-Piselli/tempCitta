Console.WriteLine("inserisci il numero di temperature-citta");
int n=int.Parse(Console.ReadLine());

string[] cit=new string[n];
double[] temp=new double[n];

double min=0, max=0,med=0;
string minS="",maxS="",citTempMagg="";

for(int i=0; i<n; i++)
{
    Console.WriteLine("inserisci il nome della " + (i+1) + "a citta");
    cit[i] = Console.ReadLine();
    Console.WriteLine("inserisci la temperatura della " + (i+1) + "a citta");
    temp[i]=double.Parse(Console.ReadLine());
    if (i == 0)
    {
        min = temp[i];
        minS = cit[i];
        max = temp[i];
        maxS = cit[i];
    }
    else if (temp[i] < min)
    {
        min = temp[i];
        minS = cit[i];
    }
    else if (temp[i] > max) 
    {
        max= temp[i];
        maxS = cit[i];
    }
    med += temp[i];
}
med = med / temp.Length;
for(int i = 0; i < n; i++)
{
    if (temp[i] > med)
    {
        citTempMagg =citTempMagg+ cit[i]+" ";
    }
}
Console.WriteLine("la citta con la temperatura piu' alta e' "+maxS+" con una temperatura di "+max);
Console.WriteLine("la citta con la temperatura piu' bassa e' "+minS+" con una temperatura di "+min);
Console.WriteLine("la media delle temperature e' di "+med);
Console.WriteLine("le citta con temperature sopra alla media sono "+citTempMagg);