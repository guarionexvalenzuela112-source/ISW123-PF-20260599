using System;

public interface IVencible
{
    DateTime FechaVencimiento { get; }
  bool EstaVencida { get; }
}