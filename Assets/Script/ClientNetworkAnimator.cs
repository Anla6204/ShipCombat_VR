using System.Net;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class ClientNetworkAnimator : NetworkAnimator
{
    protected override bool OnIsServerAuthoritative()
    {
        return false; // Client authoritative
    }
}
