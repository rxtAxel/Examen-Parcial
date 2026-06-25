using System;
class Program
{
    static void Main()
    {
        PacienteUCI paciente = new PacienteUCI();
        string entrada = "";

        while (entrada != "salir")
        {
            Console.Write("FC: ");
            entrada = Console.ReadLine();
            if (entrada == "salir") break;

            Console.Write("PS: ");
            string entradaPS = Console.ReadLine();

            paciente.SetFC(int.Parse(entrada));
            paciente.SetPS(int.Parse(entradaPS));
            paciente.EvaluarEstado();
        }
    }
}
class PacienteUCI
{
    private int frecuenciaCardiaca;
    private int presionSistolica;
    private string estado;
    private int ciclosNormales;

    public void SetFC(int fc) { frecuenciaCardiaca = fc; }
    public void SetPS(int ps) { presionSistolica = ps; }
    public int GetFC() { return frecuenciaCardiaca; }
    public int GetPS() { return presionSistolica; }

    public void EvaluarEstado()
    {
        if (frecuenciaCardiaca > 120 && presionSistolica < 90)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ALERTA DE SHOCK CARDIOGÉNICO");
            Console.ResetColor();
            ciclosNormales = 0;
        }
        else if (frecuenciaCardiaca < 50 && presionSistolica > 140)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("¡ALERTA DE BRADICARDIA HIPERTENSIVA!");
            Console.ResetColor();
            ciclosNormales = 0;
        }
        else
        {
            ciclosNormales++;
            Console.WriteLine("Valores normales. Ciclos seguidos: " + ciclosNormales);

            if (ciclosNormales >= 4)
            {
                estado = "Estable";
                Console.WriteLine("Paciente estable.");
            }
        }
    }
}
