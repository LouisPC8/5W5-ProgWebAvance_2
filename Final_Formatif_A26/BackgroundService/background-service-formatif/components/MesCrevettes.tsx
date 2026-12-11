interface Crevette {
  nom: string;
  indexImage: number;
}

interface MesCrevettesProps {
  crevettes: Crevette[];
}

export default function MesCrevettes({ crevettes }: MesCrevettesProps) {
  return (
    <div className="h-full overflow-y-scroll">
      <h2 className="mb-2 text-lg font-bold">Vos crevettes</h2>
      {crevettes.map((crevette, i) => (
        <div key={i}>
          <img
            className="inline w-[60px]"
            src={`/images/crevette${crevette.indexImage}.png`}
            alt={crevette.nom}
          />{" "}
          {crevette.nom}
        </div>
      ))}
    </div>
  );
}
