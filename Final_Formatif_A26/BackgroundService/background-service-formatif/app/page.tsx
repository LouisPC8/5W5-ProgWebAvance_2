"use client";

import { useEffect, useRef, useState } from "react";
import { HubConnection, HubConnectionBuilder, LogLevel } from "@microsoft/signalr";

import { Button, BorderedContainer, LoginView } from "ui-exercices-5w5"
import MesCrevettes from "@/components/MesCrevettes";

const API_URL = "http://localhost:5080/";
const ACCOUNT_URL = API_URL + "api/Account";

interface Crevette {
  nom: string;
  indexImage: number;
}

interface CompteUsagerDTO {
  budget: number;
  crevettes: Crevette[];
}

export default function Home() {
  const [hubConnection, setHubConnection] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  
  const [compteUsager, setCompteUsager] = useState<CompteUsagerDTO | null>(null);
  const [crevetteAVendre, setCrevetteAVendre] = useState<Crevette | null>(null);
  const [montantEnchere, setMontantEnchere] = useState(0);
  const [acheteurUserName, setAcheteurUserName] = useState<string | null>(null);

  
  function connectToHub() {
    const newHubConnection = new HubConnectionBuilder()
                              .withUrl(API_URL + "crevette", { accessTokenFactory: () => sessionStorage.getItem("token")! })
                              .withAutomaticReconnect()
                              .configureLogging(LogLevel.Information)
                              .build();
                              

    newHubConnection.on("CompteUsager", (data: CompteUsagerDTO) => {
      setIsConnected(true);
      setCompteUsager(data);
    });

    // TODO: Il faut mettre à jour la crevette à vendre à chaque fois que le serveur en annonce une nouvelle.
    newHubConnection.on("CrevetteAVendre",(crevette:Crevette) =>{
      setCrevetteAVendre(crevette);
    });
    // TODO: Il faut mettre à jour le userName de l'acheteur et le montant de l'enchère courante à chaque fois que quelqu'un fait une nouvelle enchère.

    newHubConnection.on("Enchere", (userName:String, valeur:number) => {
      setMontantEnchere(valeur);
      setAcheteurUserName(userName);
    })

    newHubConnection.on("MiseAJourGagnant", (user: CompteUsagerDTO) =>{
      if(user.id == compteUsager.id){
      console.log(user + " a gagné l'enchère")
      setCompteUsager(user);
      }
    });

    newHubConnection.on("EnchereTerminee", (crevette:Crevette, userName:string, montant:number) => {
      alert(
        `L'enchère est terminée! Le gagnant de la crevette ${crevette.nom} est ${userName} avec une enchère de ${montant}$`,
      );
      setAcheteurUserName(null);
      setMontantEnchere(0);
    });

    newHubConnection
      .start()
      .then(() => console.log("Connected to Hub"))
      .catch((err) => console.log("Error while starting connection: " + err));

    setHubConnection(newHubConnection);
  }

  function monterEncheres() {
    hubConnection?.invoke("MonterEncheres");
  }

  async function logout() {
    if(hubConnection){
      hubConnection.stop();
      setHubConnection(null);
    }
    setIsConnected(false);

    setMontantEnchere(0);
    setCompteUsager(null);
    setAcheteurUserName(null);
    setCrevetteAVendre(null);
  }

  const zone = "m-2 border border-black p-2 text-lg";
  
  function RenderContent(){
    return (
    <div className="flex w-full">
      <div className={zone + " mt-8 h-[360px] w-1/2"}>
        {!isConnected ? (
          <div>
            <div>Pas connecté au Hub..</div>
            <br />
            <Button type="button" onClick={connectToHub}>
              Se connecter au Hub
            </Button>
          </div>
        ) : (
          <div>
            {compteUsager && (
              <div>
                Connecté! Vous avez un budget de{" "}
                <b>{compteUsager.budget}</b> $!
              </div>
            )}
            {crevetteAVendre ? (
              <div className="mt-2">
                Nom de la crevette à vendre: <b>{crevetteAVendre.nom}</b>
                <div>
                  <img
                    className="w-[300px]"
                    src={`/images/crevette${crevetteAVendre.indexImage}.png`}
                    alt={crevetteAVendre.nom}
                  />
                </div>
              </div>
            ) : (
              <div className="mt-2">
                <b>Aucune crevette à vendre pour le moment???</b>
              </div>
            )}
            <div className="mt-4">
              <div>Prix actuel: {montantEnchere} $</div>
              <div>Acheteur actuel: {acheteurUserName ?? "AUCUN"}</div>
              <Button type="button"  onClick={monterEncheres}>
                Monter enchères
              </Button>
            </div>
          </div>
        )}
      </div>

      <div className={zone + " mt-8 h-[360px] w-[40%]"}>
        {isConnected && compteUsager && (
          <MesCrevettes crevettes={compteUsager.crevettes} />
        )}
      </div>
    </div>);
  }

  return (
    <div className="mx-auto w-[1200px] max-w-full">
      <LoginView apiUrl={ACCOUNT_URL} onLogout={logout} />
      <BorderedContainer className="p-6 mt-2">
        {RenderContent()}
      </BorderedContainer>
    </div>
  );
}
