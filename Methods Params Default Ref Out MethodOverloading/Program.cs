namespace Methods_Params_Default_Ref_Out_MethodOverloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PrintHello();
            //PrintNameAndSurname("Messi", "Leo");
            //Console.WriteLine(SumTwoElements(19, 11));
            //Console.WriteLine(CompareTwoElements(5.5, 3.3));
            //int[] arr = { 1, 2, 3, 4, 5 };
            //Console.WriteLine(SumOfArrayElements(arr));
            //Console.WriteLine(RemoveSpaceFromString("H e l l o"));
            //int[]result=(AddElementToArray(new int[] {33, 44}, 55)); 
            //foreach (int item in result)
            //    Console.WriteLine(item);
            //PrintArrayElements("Charlie","Bob");
            //Factorial(3, 4, 5);
            //MinEded(5, 3, 8, 9, 4);
            //CharacterUsedOnlyOneTime("kertenkele");
            //SadeVeYaMurekkebEded(12);
            //EnCoxTekrarlanan("salam necesen necesen salam");
            AreaofTriangle(3, 4, 60);
            //MiddleCharacter("sever");
            //SadeReqemCemi(123);
            //int eded = int.Parse(Console.ReadLine());
            //EnBoyukEdedYarat(eded);
            //int eded = int.Parse(Console.ReadLine());
            //ArtanSiraYoxluyan(eded);
            //int eded = int.Parse(Console.ReadLine());
            //AzalanSiraYoxluyan(eded);


        }
        public static void PrintHello()
        {
            Console.WriteLine("Hello!");
        }
        public static void PrintNameAndSurname(string name, string surname)
        {
            Console.WriteLine(name + " " + surname);
        }
        public static int SumTwoElements(int a, int b)
        {
            return a + b;
        }
        public static bool CompareTwoElements(double a, double b)
        {
            if (a > b)
                return true;
            else return false;
        }
        public static int SumOfArrayElements(int[] arr)
        {
            int sum = 0;
            foreach (int num in arr)
            {
                sum += num;
            }
            return sum;
        }
        public static string RemoveSpaceFromString(string word)
        {
            string newWord = string.Empty;
            foreach (char letter in word)
                if (letter != ' ')
                    newWord += letter;
            return newWord;
        }
        public static int[] AddElementToArray(int[] arr, int element)
        {
            int[] newArr = new int[arr.Length + 1];
            for (int i = 0; i < arr.Length; i++)
                newArr[i] = arr[i];
            newArr[newArr.Length - 1] = element;
            return newArr;

        }
        public static void PrintArrayElements(params string[] names)
        {
            foreach (var name in names)
                Console.WriteLine(name);
        }
        public static int[] Factorial(params int[] nums)
        {

            int[] factorials = new int[nums.Length];

            for (int i = 0; i < nums.Length; i++)
            {
                int f = 1;
                for (int j = 1; j <= nums[i]; j++)
                {
                    f *= j;
                }
                factorials[i] = f;
            }

            Console.WriteLine("Faktorial massiv:");
            for (int i = 0; i < factorials.Length; i++)
            {
                Console.Write(factorials[i] + " ");
            }
            return factorials;
        }
        public static int MinEded(params int[] nums)
        {

            int min = nums[0];
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] < min)
                    min = nums[i];
            }
            Console.WriteLine(min);
            return min;
        }
        public static string CharacterUsedOnlyOneTime(string word)
        {
            int i;

            for (i = 0; i < word.Length; i++)
            {
                int say = 0;

                for (int j = 0; j < word.Length; j++)
                {
                    if (word[i] == word[j])
                        say++;
                }

                if (say == 1)
                {
                    break;
                }
            }

            if (i < word.Length)
            {
                Console.WriteLine(word[i]);
                return word[i].ToString();
            }
            else
            {
                Console.WriteLine("Belə simvol tapılmadı.");
                return "";

            }
        }
        public static void SadeVeYaMurekkebEded(int eded)
        {

            bool sade = true;
            for (int i = 0; i < eded; i++)
            {
                for (int j = 2; j < eded; j++)
                {
                    if (eded % j == 0 && eded != j)
                    {
                        sade = false;
                        break;
                    }
                }
                if (!sade) break;
            }

            if (eded < 2)
                Console.WriteLine("eded ne sade ne murekkebdir");
            else if (sade)
                Console.WriteLine(eded + "sade ededdir");
            else
                Console.WriteLine(eded + "murekkkebdir");
        }
        public static void Polindrom(int N, int M)
        {


            bool tapildi = false;

            for (int i = N; i <= M; i++)
            {
                if (i < 0) continue;

                int original = i;
                int reversed = 0;
                int tmp = original;

                while (tmp > 0)
                {
                    int digit = tmp % 10;
                    reversed = reversed * 10 + digit;
                    tmp /= 10;
                }

                if (reversed == original)
                {
                    Console.Write(original + " ");
                    tapildi = true;
                }
            }

            if (!tapildi)
            {
                Console.WriteLine("Heç bir palindrom ədəd tapılmadı.");

            }
            else
            {
                Console.WriteLine();
            }
        }
        public static string EnCoxTekrarlanan(string metn)
        {

            int maxSay = 0;
            char enCoxSimvol = ' ';

            for (int i = 0; i < metn.Length; i++)
            {
                char cari = metn[i];
                int say = 0;


                if (cari == ' ')
                    continue;


                for (int j = 0; j < metn.Length; j++)
                {
                    if (metn[j] == cari)
                        say++;
                }


                if (say > maxSay)
                {
                    maxSay = say;
                    enCoxSimvol = cari;
                }
            }

            Console.WriteLine($"En çox tekrarlanan simvol: '{enCoxSimvol}'");
            Console.WriteLine($"Tekrarlanma sayı: {maxSay}");
            return enCoxSimvol.ToString();
            return maxSay.ToString();


        }
        public static double AreaofTriangle(double a, double b, double c)
        {
            if (a + b > c && a + c > b && b + c > a)
            {

                double max = a;
                double k1 = b;
                double k2 = c;

                if (b > max)
                {
                    max = b;
                    k1 = a;
                    k2 = c;
                }

                if (c > max)
                {
                    max = c;
                    k1 = a;
                    k2 = b;
                }


                if (Math.Abs(max * max - (k1 * k1 + k2 * k2)) < 0.0001)
                {
                    Console.WriteLine("Bu, düzbuçaqlı üçbucaqdır.");
                }
                else
                {
                    Console.WriteLine("Bu, düzbuçaqlı üçbucaq deyil.");
                }
            }
            else
            {
                Console.WriteLine("Bu tərəflərlə üçbucaq qurmaq mümkün deyil!");
            }
            return 0;
        }
        public static string MiddleCharacter(string metn)
        {

            int uzunluq = metn.Length;

            if (uzunluq % 2 == 1)
            {

                int orta = uzunluq / 2;
                Console.WriteLine("Ortadakı simvol: " + metn[orta]);
            }
            else
            {

                int orta1 = (uzunluq / 2) - 1;
                int orta2 = uzunluq / 2;
                Console.WriteLine("Ortadakı simvollar: " + metn[orta1] + "" + metn[orta2]);
            }
            return metn;
        }
        public static int SadeReqemCemi(int eded)
        {

            int qaliq;
            int cem = 0;

            Console.WriteLine("Verilmiş ədəd: " + eded);

            int temp = eded;

            while (temp > 0)
            {
                qaliq = temp % 10;


                if (qaliq == 2 || qaliq == 3 || qaliq == 5 || qaliq == 7)
                {
                    cem += qaliq;
                }

                temp /= 10;
            }

            Console.WriteLine("Sade reqemlerin cemi: " + cem);
            return cem;
        }
        public static void EnBoyukEdedYarat(int eded)
        {
            if (eded < 100 || eded > 999)
            {
                Console.WriteLine("Zəhmət olmasa 3 rəqəmli ədəd daxil et!");
            }
            else
            {
                int a = eded / 100;
                int b = (eded / 10) % 10;
                int c = eded % 10;


                int temp;

                if (a < b)
                {
                    temp = a; a = b; b = temp;
                }
                if (a < c)
                {
                    temp = a; a = c; c = temp;
                }
                if (b < c)
                {
                    temp = b; b = c; c = temp;
                }

                int enBoyuk = a * 100 + b * 10 + c;
                Console.WriteLine("En böyük mümkün eded: " + enBoyuk);

            }
        }
        public static int ArtanSiraYoxluyan(int eded)
        {
            int temp = eded;
            int sonuncuR = temp % 10;
            temp /= 10;

            bool artan = true;

            while (temp > 0)
            {
                int indiR = temp % 10;

                if (indiR >= sonuncuR)
                {
                    artan = false;
                    break;
                }

                sonuncuR = indiR;
                temp /= 10;
            }

            if (artan)
            {
                Console.WriteLine("Artan sıradır");
            }
            else
            {
                Console.WriteLine("Artan sıra deyil");
            }
            return eded;
        }
        public static int AzalanSiraYoxluyan(int eded)
        {
            int temp = eded;
            int sonuncuR = temp % 10;
            temp /= 10;
            bool azalan = true;
            while (temp > 0)
            {
                int indiR = temp % 10;
                if (indiR <= sonuncuR)
                {
                    azalan = false;
                    break;
                }
                sonuncuR = indiR;
                temp /= 10;
            }
            if (azalan)
            {
                Console.WriteLine("Azalan sıradır");
            }
            else
            {
                Console.WriteLine("Azalan sıra deyil");
            }
            return eded;
        }
    }
}
