"use client";

export default function Home() {

  const rotationKeyframes: Keyframe[] = [
      { transform: 'rotate(0deg)' },
      { transform: 'rotate(360deg)' }
  ];

  const scaleKeyframes: Keyframe[] = [
      { transform: 'scale(1)' },
      { transform: 'scale(2)' },
      { transform: 'scale(1)' }
  ];

  const translateKeyframes: Keyframe[] = [
      { transform: 'translateX(0)' },
      { transform: 'translateX(150%)' },
      { transform: 'translateX(50%)' }
  ];
  
  var infinite = false;

  const animer =
   async (elementId:string, keyframes: Keyframe[], durationMS:number, garderLesValeursFinales:boolean = false) => 
  {
  const element = document.getElementById(elementId);
  let animation = element?.animate(keyframes, { duration: durationMS, fill: garderLesValeursFinales ? 'forwards' : 'none' });
  await animation?.finished;
  };
  const jouerAnimationsJS = async () => {
    animer("carreRouge",rotationKeyframes,4000);
    await new Promise(resolve => setTimeout(resolve, 2000));
    await animer("carreVert",scaleKeyframes,2000);
    animer("carreRouge",translateKeyframes,3000,true);
    animer("carreVert",translateKeyframes,3000,true);

    // TODO: Implémentez la logique pour jouer la séquence d'animations sur les carrés rouge et vert
  };

  const jouerAnimationsJSEnBoucle = async () => {
    // TODO: Implémentez la logique pour jouer les animations en boucle
    infinite = true;

    while (infinite) {
      jouerAnimationsJS();
      await new Promise(resolve => setTimeout(resolve, 9000));
    }
    
  };

  return (
    <main className="page-shell">
      <header className="hero">
        <h1>Animations React</h1>
      </header>

      <div className="demo-grid">
        <section className="demo-card">
          <div className="section-heading">
            <div>
              <h2>Animation JavaScript</h2>
            </div>
          </div>
          <p className="description">
            Une rotation du carré rouge en 4 secondes, puis un agrandissement du carré vert en 2 secondes. Ensuite un déplacement vers la droite, puis la gauche des deux carrées en 3 secondes.
          </p>
          <div className="button-row">
            <button   type="button" onClick={jouerAnimationsJS}>Animer une fois</button>
            <button   type="button" className="secondary-button" onClick={jouerAnimationsJSEnBoucle}>
              Jouer en boucle
            </button>
          </div>
          <div className="stage two-squares" aria-label="Carrés animés">
            <div id="carreRouge" className={`square red`}>
              <svg viewBox="0 0 24 24" className="w-22 h-22 text-white" fill="none" stroke="currentColor" strokeWidth={2.5} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true"><path d="M12 19V5M5 12l7-7 7 7" /></svg>
            </div>
            <div id="carreVert" className={`square green`} />
          </div>
        </section>
      </div>
    </main>
  );
}
