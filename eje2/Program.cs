using System;
using eje2;

string datosDelPedido = "ID: 123, Dest: Lima, Peso: 2kg";

Console.WriteLine("Ejecutando envío con Rappi:");
GestorEnvios gestorRappi = new GestorRappi();
gestorRappi.ProcesarEnvio(datosDelPedido);

Console.WriteLine("-----------------------------");

Console.WriteLine("Ejecutando envío con Olva:");
GestorEnvios gestorOlva = new GestorOlva();
gestorOlva.ProcesarEnvio(datosDelPedido);
