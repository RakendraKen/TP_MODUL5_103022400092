public class DataGeneric<T>
{
    public T Data { get; set; }

    public DataGeneric(T data)
    {
        this.Data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + this.Data);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        DataGeneric<string> dataNim = new DataGeneric<string>("12345"); 
        dataNim.PrintData();
    }
}