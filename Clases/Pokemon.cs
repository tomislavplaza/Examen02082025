using System;

public class Pokemon
{
    // Atributos privados
    private string tipo;
    private int nivel;
    private double poderBase;
    private double poderFinal;       // calculado
    private string region;
    private bool esLegendario;       // calculado
    private DateTime fechaRegistro;  // calculado

    // Construct
    public Pokemon(string tipo, int nivel, double poderBase, string region)
    {
        this.tipo = tipo;
        this.nivel = nivel;
        this.poderBase = poderBase;
        this.region = region;

        // Atr. Calc. Autom.
        this.poderFinal = nivel * poderBase;
        this.esLegendario = nivel >= 50;
        this.fechaRegistro = DateTime.Now;
    }

    // Prop. Public
    public string Tipo { get => tipo; set => tipo = value; }
    public int Nivel { get => nivel; set => nivel = value; }
    public double PoderBase { get => poderBase; set => poderBase = value; }
    public string Region { get => region; set => region = value; }

    // SoloLec
    public double PoderFinal => poderFinal;
    public bool EsLegendario => esLegendario;
    public DateTime FechaRegistro => fechaRegistro;
}