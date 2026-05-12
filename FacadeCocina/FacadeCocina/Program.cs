using System;

namespace PatronesDiseno
{
    // --- SUBSISTEMA COMPLEJO (La Cocina) ---
    // Estas clases representan la complejidad interna que el cliente no debe ver.

    public class Cocinero
    {
        public void PrepararIngredientes() => Console.WriteLine("Cocinero: Picando ingredientes y preparando especias...");
        public void CocinarPlato() => Console.WriteLine("Cocinero: El plato se está cocinando al fuego...");
    }

    public class Lavaplatos
    {
        public void PrepararPlatoLimpio() => Console.WriteLine("Lavaplatos: Seleccionando y puliendo un plato limpio...");
    }

    public class Inventario
    {
        public void ActualizarStock() => Console.WriteLine("Sistema: Se han descontado los ingredientes del inventario.");
    }

    // --- LA FACHADA (El Mesero) ---
    // Esta es la clase clave. Proporciona una interfaz simple al cliente 
    // y coordina todas las llamadas al subsistema complejo.

    public class MeseroFacade
    {
        // La fachada tiene acceso a los componentes del subsistema
        private readonly Cocinero _cocinero;
        private readonly Lavaplatos _lavaplatos;
        private readonly Inventario _inventario;

        public MeseroFacade()
        {
            _cocinero = new Cocinero();
            _lavaplatos = new Lavaplatos();
            _inventario = new Inventario();
        }

        // Este es el método simplificado para el Cliente
        public void AtenderPedido()
        {
            Console.WriteLine(">>> MESERO: 'Recibido, en un momento traigo su orden' <<<");
            Console.WriteLine("---------------------------------------------------------");

            // La fachada decide qué pasos seguir y en qué orden
            _lavaplatos.PrepararPlatoLimpio();
            _inventario.ActualizarStock();
            _cocinero.PrepararIngredientes();
            _cocinero.CocinarPlato();

            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine(">>> MESERO: 'Aquí tiene su comida. ¡Buen provecho!' <<<");
        }
    }

    // --- EL CLIENTE ---
    // El cliente solo conoce la Fachada. No tiene que preocuparse por 
    // cómo funciona la cocina por dentro.

    class Program
    {
        static void Main(string[] args)
        {
            // Creamos la fachada
            MeseroFacade mesero = new MeseroFacade();

            // El cliente solo pide una cosa
            mesero.AtenderPedido();

            // Mantenemos la consola abierta
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
