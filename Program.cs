// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


//texto
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;


//------STRING TEXTO


//string nome = "ana";
//cwl atalho
// Console.WriteLine(nome);

// nome = "julia";
// // Console.WriteLine(nome);   
// // Console.WriteLine("Olá " + nome);
// // Console.WriteLine($"Olá {nome}"); da no mesmo valor

// nome = "      ana   ";

// Console.WriteLine($"Olá {nome}");

//trim corta espaços em branco
// string nomeTratado = nome.Trim();
// Console.WriteLine($"Olá {nomeTratado}");


//length faz uma contagem dos caracteres
// Console.WriteLine(nome.Length);
// Console.WriteLine(nomeTratado.Length);

//Replace altera letras e palavras
//string frase = "Crepusculo melhor filme!";
//string fraseModificada = frase.Replace("melhor", "pior");
// Console.WriteLine(fraseModificada);

//Conatains procura,busca a palavra
// Console.WriteLine(fraseModificada.Contains("melhor"));

//bool palavraEncontrada = fraseModificada.Contains("pior");
//bool palavraEncontrada = fraseModificada.StartsWith("pior");procurar se a string começa 
//bool palavraEncontrada = fraseModificada.EndsWith("pior"); procura se a string termina 
// Console.WriteLine(palavraEncontrada);

//Write= digitar/escrever 
//Console.WriteLine($"Digite um numero: ");
//Read=ler o que o usuario digitou!
//string? numero = Console.ReadLine();
//Console.WriteLine(numero);

//exercicio: peça o nome do usuario e mostre uma mensagem de boas vindas.

// Console.WriteLine("Digite seu nome: ");
// string? nome = Console.ReadLine();
// Console.WriteLine($"Boas vindas {nome}");

//------TIPOS DE DADOS NÚMERICOS

// string idade ="20";
// int idade = 20; //possibilidade de fazer um calculo
// double altura= 1.70;//casas decimais !!casa decimal sempre com ponto "."!!
// float temperatura= 25.1f;// F= poucas casas decimais

//operadores aritimeticos
// int x = 10;
// int y = 5;

// Console.WriteLine(x + y);//soma
// Console.WriteLine(x - y);//subtração
// Console.WriteLine(x * y);//multiplicação
// Console.WriteLine(x / y);//divisão resultado inteiro
// Console.WriteLine(x % y);//resto da divisão

// Console.WriteLine(Math.Pow(10, 5));// potencia
// Console.WriteLine(Math.Sqrt(25));// raiz quadrada
// Console.WriteLine(Math.Round(3.6));//arredondar
// Console.WriteLine(Math.Max(3, 15));//maximo
// Console.WriteLine(Math.Min(3, 15));//minimo


// Console.WriteLine($"Digite um numero: ");
// string numero = Console.ReadLine();
//int numeroConvertido = int.Parse(numero);//converter direto para inteiro

// int.TryParse(numero, out int numeroConvertido);//garante que nao vai dar erro no sistema
// Console.WriteLine($"o resultado da multiplicação é: {numeroConvertido * 2}");

// bool maiorIdade = true;
// bool maiorIdade = false;

// Console.WriteLine($"Digite sua idade: ");
// string idadeDigitada = Console.ReadLine();
// int idadeNumero = int.Parse(idadeDigitada); 
// ---mesma função
// int idade = int.Parse(Console.ReadLine());

//SE A IDADE > 18
//MOSTRAR "MAIOR DE IDADE"
//SE NAO
//MOSTRO "MENOR DE IDADE"

// if (idade >= 18)
// {
//     Console.WriteLine($"Maior de idade");

// } else
// {
//     Console.WriteLine($"Menor de Idade");

// }

//-----------PEÇA UMA NOTA E INFORME SE ESTA APROVADO (>=7)

// Console.WriteLine($"Digite sua nota: ");
// int nota = int.Parse(Console.ReadLine());      

// if (nota >= 7)
// {
//     Console.WriteLine($"Aprovado😊");

// }
// else
// {
//     Console.WriteLine($"Reprovado😒");

// }

// if (idade <= 10)
// {
//     Console.WriteLine($"nenenzinho👶");
// }
// else if (idade <= 18)
// {
// Console.WriteLine($"Jovenzinho👦");
// } else
// {
//     Console.WriteLine($"Adultinho👨‍🦰");
// }


//PEÇA UMA NOTA E INFORME SE ESTA APROVADO (>=7), EM RECUPERAÇÃO (>=5) OU REPROVADO 

// if (nota >= 7)
// {
//     Console.WriteLine($"Aprovado😊");
// }
// else if (nota >=5)
// {
//      Console.WriteLine($"Recuperação😐");
// }else
// {
//      Console.WriteLine($"Reprovado😒");
// }

// Console.WriteLine($"Selecione um prato: ");
// string prato = Console.ReadLine();

// //similar ao if, estrutra de decisão, somente igualdade ==, como uma lista.
// switch (prato)
// {
//     case "coca":
//     case "arroz":
//         Console.WriteLine($"Valor é: R$10,00");
//         break;
//     case "macarrao":
//         Console.WriteLine($"Valor é: R$18,00");
//         break;
//     default:
//             Console.WriteLine($"Não temos essa opção");
//         break;
// }

//peça um numero de 1  a 7 e mostre o dia da semana

// Console.WriteLine($"Selecione um numero de 1 a 7: ");
// string semana = Console.ReadLine();

// switch (semana)
// {
//     case "1":
//         Console.WriteLine($"Domingo");
//         break;
//     case "2":
//         Console.WriteLine($"Segunda");
//         break;
//     case "3":
//         Console.WriteLine($"Terça");
//         break;
//     case "4":
//         Console.WriteLine($"Quarta");
//         break;
//     case "5":
//         Console.WriteLine($"Quinta");
//         break;
//     case "6":
//         Console.WriteLine($"Sexta");
//         break;
//     case "7":
//         Console.WriteLine($"Sabádo");
//         break;

//     default:
//         Console.WriteLine($"Não temos esse dado.");
//         break;
// }

// //Data
// Console.WriteLine(DateTime.Now);
// DateTime agora = DateTime.Now;
// Console.WriteLine(agora.ToShortDateString());
// Console.WriteLine($"hoje é dia {agora.Day}");

// //ESCREVA NO CONSOLE "HOJE E DIA DD DE MMMMM DE AAAA - DIADASEMANA e faltam ddd dias pra acabar o ano"
// Console.WriteLine(DateTime.Now);
// DateTime dia = DateTime.Now;
// string mesNome = "";
// string diaSemana = "";

// switch (dia.Month)
// {
//     case 1:
//         mesNome = $"Janeiro";
//         break;
//     case 2:
//         mesNome = $"Fevereiro";
//         break;
//     case 3:
//         mesNome = $"Março";
//         break;
//     case 4:
//         mesNome = $"Abril";
//         break;
//     case 5:
//         mesNome = $"Maio";
//         break;
//     case 6:
//         mesNome = $"Junho";
//         break;
//     case 7:
//         mesNome = $"Julho";
//         break;
//     case 8:
//         mesNome = $"Agosto";
//         break;
//     case 9:
//         mesNome = $"Setembro";
//         break;
//     case 10:
//         mesNome = $"Outubro";
//         break;
//     case 11:
//         mesNome = $"Novembro";
//         break;
//     case 12:
//         mesNome = $"Dezembro";
//         break;
// }
// switch (dia.DayOfWeek)//correção do prof: (dia.Dayofweek.ToString()), nao precisa colocar: case DayOfWeek.Sunday: "banana",
// to string() ele coverte dados.Muito importante.
// Console.WriteLine($"{dia.ToString("dddd")}") dddd é dia da semana.


// {
//     case DayOfWeek.Sunday: //Só escrever o nome em ingles, por conta do to string() ex:"Sunday".
//         diaSemana = "Domingo";
//         break;
//     case DayOfWeek.Monday:
//         diaSemana = "Segunda-feira";
//         break;
//     case DayOfWeek.Tuesday:
//         diaSemana = "Terça-feira";
//         break;
//     case DayOfWeek.Wednesday:
//         diaSemana = "Quarta-feira";
//         break;
//     case DayOfWeek.Thursday:
//         diaSemana = "Quinta-feira";
//         break;
//     case DayOfWeek.Friday:
//         diaSemana = "Sexta-feira";
//         break;
//     case DayOfWeek.Saturday:
//         diaSemana = "Sabádo";
//         break;
// }

// Console.WriteLine(dia.ToShortDateString());
// Console.WriteLine($"Hoje é dia {dia.Day} de {mesNome} de {dia.Year}, {diaSemana} e faltam {365-dia.DayOfYear} dias para terminar o ano");


// ------ARRAY
// string[] nomes = new string[10]; //cabe 7 strings de uma vez só, !!que vai de 0 a 6!!
// nomes [0] = "Ana";
// nomes [5] = "Igor";
// Console.WriteLine($"{nomes[5]}");

// bool[] seila = new bool [6];

// int [] valores = {5, 8, 6, 0, 7}; //quando você ja sabe o que vai colocar na lista, !!SEMPRE COMEÇA DO 0!!
// Console.WriteLine($"{valores[4]}");


//----ESTRUTURA DE REPETIÇÃO 
//FOR => REPETE UM NUMERO ESPECIFICO DE VEZES(QUANDO EU SEI QUANTAS VEZES VAI REPETIR)
// for (int i = 0;  i < 10; i++)
// {
//     Console.WriteLine($"{i}");
// }


// string[] nomes = new string[10]; 
// nomes [5] = "Igor";
// for (int i = 0; i < nomes.Length; i++)
// {
//     Console.WriteLine($"{nomes[i]}");

// }

// 1 x 1
// 1 x 2
// 1 x 3


// for (int i = 0; i <= 500; i=i+50)
// {
//     Console.WriteLine($"1 x {i} = {1 * i}");
// }

// Peça 5 nomes e armaneze em um array

// string[] nomes = new string[5];//Cria um vetor (array) chamado nomes que pode armazenar 5 posições do tipo string (texto)
// for (int i = 0; //começa o contador na posição 0
//  i < nomes.Length;//repete enquanto i for menor que o tamanho do vetor (5
//   i++) //incrementa 1 a cada repetição 
// {
//     Console.Write($"Digite o {i + 1}º nome: "); //Exibe uma mensagem, {i + 1} é usado porque o índice começa em 0, mas para o usuário fica mais natural começar em 1.
//     nomes[i] = Console.ReadLine(); //Lê o que o usuário digitou no console e armazena na posição i do vetor nomes.
// }

// Console.WriteLine("Nomes armazenados:");//exibe uma mensagem para exibir os nomes armazenados.

// for (int i = 0; i < nomes.Length; i++) //Inicia outro laço for para percorrer novamente o vetor, agora para mostrar os nomes armazenados.
// {
//     Console.WriteLine(nomes[i]);//Mostra na tela o nome que está armazenado na posição i do vetor.
// }

//CORREÇÃO PROFS 
// string[] nomes = new string[5];

// for (int i = 0; i < 5; i++) // inves de nomes.Length colocar direto a quantidade em numero.
// {
//     Console.WriteLine($"Digite {i + 1}º nome: ");
//     nomes[i] = Console.ReadLine();
// }

//Console.WriteLine($"Os nomes listados são: ");

// for (int i = 0; i < 5; i++)
// {
// Console.WriteLine($"{nomes[i]}");
// }

//---LIST
// string[] nomes = new string[5];// é declarado o numero dele, ele nao inteligente para se ajustar.
// List<string> nomes = new List<string>(); //esse nao é declarado nome, ele altera o tamanho de acordo com que vc colocar, ele se ajusta.Ele é melhor.
// adiciona elementos na lista (ainda começa sempre no 0)
// nomes.Add("ana");
// nomes.Add("julia");
// nomes.Add("yas");
// nomes.Add("meldoubleass");

// Console.WriteLine($"Nomes digitados: ");
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome);
// }

// nomes.Remove("julia");//remove um elemento da lista
//  nomes.RemoveAt(1); remove o item de uma posição
//  nomes.RemoveRange(4, 10); remove em lacuna, ex:do 4 ao 10

// Console.WriteLine($"Lista editada: ");
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome);
// }

//Peça 5 nomes e armazene em uma lista 
// List<string> nomes = new List<string>();

// for (int i = 0; i < 5; i++) 
//  {
//     Console.WriteLine($"Digite {i + 1}º nome: ");
//     nomes.Add (Console.ReadLine());
// }

// Console.WriteLine($"Nomes digitados:");
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome);
// }
//TUDO CERTOOO!!

// List<string> nomes = new List<string>();
// nomes.Add("ana");
// nomes.Add("igu");
// nomes.Add("neymar");

// Console.WriteLine($"{nomes.Count}"); quantidade de itens
// Console.WriteLine(nomes.Find( cadaItem (ou x) => cadaItem == "neymar")); comparação. para encontrar algo na lista.

// List<int> numeros = new List<int> {10, 15, 20, 25, 30};
// List<int> numerosFiltrados = numeros.FindAll (cadaItem => cadaItem > 15);

// foreach (int n in numerosFiltrados)
// {
// Console.WriteLine($"{n}");
// }


// string caracterDigitado = "0";

// while (caracterDigitado != "0")//! diferente
// {
//     Console.WriteLine($"Digite um caracter: ");
//     caracterDigitado = Console.ReadLine();
// }
// Console.WriteLine($"Digitou 0");

// do
// {
//     Console.WriteLine($"Digite um caracter: ");
//     caracterDigitado = Console.ReadLine();

// } while (caracterDigitado != "0");
// Console.WriteLine($"Digitou 0");

//Solicite uma senha e continue solicitando até que acerte a senha - senha: 1234 e adiocione uma mensagem de senha incorreta ou correta
//---Só com while
// string senha = "abcd";

// while (senha != "1234")
// {
//     Console.WriteLine($"Digite a senha: ");
//     senha = Console.ReadLine();
// }
// Console.WriteLine($"Senha correta.");

//Com do while
string senha = "1234";
do
{
    Console.WriteLine($"Digite a senha: ");
    senha = Console.ReadLine();
    if (senha != "1234")
    {
        Console.WriteLine($"Senha incorreta.");
    }
} while (senha != "1234");
Console.WriteLine($"Senha correta.");


