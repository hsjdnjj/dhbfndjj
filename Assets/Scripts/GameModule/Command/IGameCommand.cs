using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ÃüÁî½Ó¿Ú
public interface IGameCommand
{
    bool Execute();
    void Undo();
    bool CanExecute();
}
