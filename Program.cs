/*using System;

class Figura
{
    public virtual double SacarArea()
    {
        return 0;
    }
}

class Triangulo : Figura
{
    public double baseT;
    public double alto;

    public Triangulo(double b, double h)
    {
        baseT = b;
        alto = h;
    }

    public override double SacarArea()
    {
        return (baseT * alto) / 2;
    }
}

class Rectangulo : Figura
{
    public double largo;
    public double ancho;

    public Rectangulo(double l, double a)
    {
        largo = l;
        ancho = a;
    }

    public override double SacarArea()
    {
        return largo * ancho;
    }
}

class Circulo : Figura
{
    public double radio;

    public Circulo(double r)
    {
        radio = r;
    }

    public override double SacarArea()
    {
        return Math.PI * radio * radio;
    }
}

class PrincipalFiguras
{
    static void Main()
    {
        Figura fig1 = new Triangulo(6, 4);
        Figura fig2 = new Rectangulo(5, 3);
        Figura fig3 = new Circulo(2.5);

        Console.WriteLine("=== ÁREAS DE FIGURAS ===");
        Console.WriteLine("Área del triángulo: " + fig1.SacarArea());
        Console.WriteLine("Área del rectángulo: " + fig2.SacarArea());
        Console.WriteLine("Área del círculo: " + fig3.SacarArea());
    }
}


using System;

class Producto
{
    public string nombre;

    public virtual void Descripcion()
    {
        Console.WriteLine("Este es un producto general sin detalles.");
    }
}

class Electronico : Producto
{
    public override void Descripcion()
    {
        Console.WriteLine($"{nombre}: Dispositivo con garantía incluida.");
    }
}

class Comida : Producto
{
    public override void Descripcion()
    {
        Console.WriteLine($"{nombre}: Producto alimenticio, mantener en lugar fresco.");
    }
}

class Prenda : Producto
{
    public override void Descripcion()
    {
        Console.WriteLine($"{nombre}: Ropa cómoda, lavar a mano si es posible.");
    }
}

class PrincipalProductos
{
    static void Main()
    {
        Producto prod1 = new Electronico() { nombre = "Televisor" };
        Producto prod2 = new Comida() { nombre = "Galletas" };
        Producto prod3 = new Prenda() { nombre = "Chumpa" };

        Console.WriteLine("=== CATÁLOGO DE PRODUCTOS ===");
        prod1.Descripcion();
        prod2.Descripcion();
        prod3.Descripcion();
    }
}
*/

using System;

class Pago
{
    public double cantidad;

    public Pago(double c)
    {
        cantidad = c;
    }

    public virtual void Procesar()
    {
        Console.WriteLine("Procesando pago...");
    }
}

class PagoCash : Pago
{
    public PagoCash(double c) : base(c) { }

    public override void Procesar()
    {
        Console.WriteLine($"Pago en efectivo de Q{cantidad} realizado correctamente.");
    }
}

class PagoConTarjeta : Pago
{
    public string numero;

    public PagoConTarjeta(double c, string n) : base(c)
    {
        numero = n;
    }

    public override void Procesar()
    {
        Console.WriteLine($"Pago de Q{cantidad} con tarjeta terminada en {numero}. Aprobado.");
    }
}

class PagoBanco : Pago
{
    public string nombreBanco;

    public PagoBanco(double c, string banco) : base(c)
    {
        nombreBanco = banco;
    }

    public override void Procesar()
    {
        Console.WriteLine($"Pago de Q{cantidad} hecho mediante transferencia desde {nombreBanco}. Confirmado.");
    }
}

class PrincipalPagos
{
    static void Main()
    {
        Pago pago1 = new PagoCash(200);
        Pago pago2 = new PagoConTarjeta(450, "3456");
        Pago pago3 = new PagoBanco(800, "Banco G&T");

        Console.WriteLine("=== SISTEMA DE PAGOS ===");
        pago1.Procesar();
        pago2.Procesar();
        pago3.Procesar();
    }
}
