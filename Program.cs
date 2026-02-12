List<string> vazifalar=new();
List<string> vazifalarHolati=new();

while (true)
{
    System.Console.Write("Vazifalarni boshqarish\n1. Vazifa qo'shish\n2. Vazifa o'chirish\n3. Vazifaning holati\n4. Vazifalar ro'yxati\n5. Chiqish\n:: ");
    int tanlov=Convert.ToInt32(Console.ReadLine());

    if (tanlov == 1)
    {
        System.Console.Write("Qanday vazifa qo'shmoqchisiz\nVazifa: ");
        string a=System.Console.ReadLine();
        System.Console.Write("Uning holati (Bajarilgan/Bajarilmagan)\n:: ");
        string b=System.Console.ReadLine();
        vazifalar.Add(a);
        vazifalarHolati.Add(b);
        System.Console.WriteLine("\n\t\t\tVazifalar");
        for(int i=0; i<vazifalar.Count; i++)
        {
            System.Console.WriteLine($"\t{i+1}. Vazifa: {vazifalar[i]} | Holati: {vazifalarHolati[i]}");
        }
        System.Console.WriteLine("\n");
    }
    else if (tanlov == 2)
    {
        for(int i=0; i<vazifalar.Count; i++)
        {
            System.Console.WriteLine($"{i+1}. Vazifa: {vazifalar[i]} | Holati: {vazifalarHolati[i]}");
        }
        System.Console.Write("Qaysi vazifani o'chirmoqchisiz\nVazifa: ");
        int index=Convert.ToInt32(System.Console.ReadLine())-1;
        vazifalar.RemoveAt(index);
        vazifalarHolati.RemoveAt(index);
        for(int i=0; i<vazifalar.Count; i++)
        {
            System.Console.WriteLine($"{i+1}. Vazifa: {vazifalar[i]} | Holati: {vazifalarHolati[i]}");
        }
    }
   else if (tanlov == 3)
{
    if (vazifalar.Count == 0)
    {
        Console.WriteLine("Vazifalar yo‘q\n");
        continue;
    }

    Console.WriteLine("\n\t\t\tVazifalar");
    for (int i = 0; i < vazifalar.Count; i++)
    {
        Console.WriteLine($"\t{i + 1}. Vazifa: {vazifalar[i]} | Holati: {vazifalarHolati[i]}");
    }

    Console.Write("\nQaysi vazifaning holatini o'zgartirmoqchisiz (T/r): ");
    int index = Convert.ToInt32(Console.ReadLine()) - 1;

    if (index < 0 || index >= vazifalar.Count)
    {
        Console.WriteLine("Noto‘g‘ri raqam\n");
        continue;
    }

    Console.Write("Yangi holat (Bajarilgan/Bajarilmagan): ");
    vazifalarHolati[index] = Console.ReadLine();

    Console.WriteLine("Vazifa holati yangilandi ✅\n");
}

    else if (tanlov == 4)
    {
        if (vazifalar.Count == 0)
        {
            System.Console.WriteLine("Hali hech qanday vazifa yo'q\n");
        }
        else
        {
            System.Console.WriteLine("\n\t\t\tVazifalar");
            for(int i=0; i<vazifalar.Count; i++)
            {
                System.Console.WriteLine($"\t{i+1}. Vazifa: {vazifalar[i]} | Holati: {vazifalarHolati[i]}");
            }
            System.Console.WriteLine("\n");
        }
       
    }
    else if (tanlov == 5)
    {
        break;
    }
}