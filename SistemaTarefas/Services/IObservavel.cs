using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaTarefas.Services;

public interface IObservavel
{
    void RegistrarObservador(IObservador observador);
    void NotificarObservadores();
}
