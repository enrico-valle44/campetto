import { Link } from "react-router";
import { buttonVariants } from "@/components/ui/button";

export function NotFoundPage() {
  return (
    <section className="flex flex-1 flex-col items-center justify-center gap-6 py-12 text-center">
      <div className="space-y-2">
        <p className="text-6xl font-bold text-muted-foreground">404</p>
        <h1 className="text-2xl font-semibold tracking-tight">
          Pagina non trovata
        </h1>
        <p className="text-muted-foreground">
          La pagina che cerchi non esiste o è stata spostata.
        </p>
      </div>
      <Link to="/" className={buttonVariants({ variant: "outline" })}>
        Torna alla home
      </Link>
    </section>
  );
}
