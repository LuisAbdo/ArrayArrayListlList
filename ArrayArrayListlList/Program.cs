//Exemplo de Array
int[] numeros = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
int[] valores;
valores = new int[2] { 20, 10 };
string[] nomes = new string[5] { "Maria", "Altair", "John", "Mister", "Diego" };

//classes Array
Array.Reverse(numeros); //Inverte a ordem dos Arrays
Array.Sort(nomes); //Sort 
int indice = Array .BinarySearch(nomes, "Pedro");
Console.WriteLine($"Encontrou pedro no indice {indice}");
//mostrar os vetores foreach
foreach(var dado in nomes)
{
    Console.WriteLine(dado);
}
for (int x=0; x<2; x++)
{
    Console.WriteLine(valores[x]);
}
//Matriz de mais do que uma dimensão
int[,] Mat1;
Mat1 = new int[2, 3];//Aqui
Mat1[0, 0] = 1; //Aqui estou atribuindo um valor para os indices 0,0
int[ , ] mat2 = new int[3, 2] { { 1, 2 }, { 3, 4 }, { 5, 6 } };

for(int lin = 0; lin<mat2.GetLength(0); lin++)
{
    for(int col = 0; col<mat2.GetLength(1); col++)
    {
        Console.WriteLine(mat2[lin, col]);

    }
}
foreach(var dado in mat2)
{
    Console.WriteLine(dado);
}