using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ink.Runtime;

public class InkExternalFunctions
{
    public void Bind(Story story)
    {
        //story.BindExternalFunction("playEmote", (string emoteName) => PlayEmote(emoteName, emoteAnimator));

        //story.BindExternalFunction("Nombre", (parametro) => Función());
        //LAS FUNCIONES SE DEBEN DECLARAR EN GLOBALS.INK
    }

    public void Unbind(Story story)
    {
        //story.UnbindExternalFunction("playEmote");
    }

}
