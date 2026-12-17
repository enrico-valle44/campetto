import { useGetAppInfo } from "@/api/generated";
import { Button } from "@/components/ui/button";
import { ApiError } from "@/lib/http";

function ApiStatus() {
  const { data, isPending, isError, error } = useGetAppInfo();

  if (isPending) {
    return (
      <p className="text-sm text-muted-foreground">Connessione al server…</p>
    );
  }

  if (isError) {
    return (
      <p className="text-sm text-destructive">
        Impossibile contattare il server
        {error instanceof ApiError ? ` (errore ${error.status})` : ""}
      </p>
    );
  }

  return <p className="text-sm text-muted-foreground">API v{data.version}</p>;
}

export function HomePage() {
  return (
    <section className="flex flex-1 flex-col items-center justify-center gap-6 py-12 text-center">
      <div className="space-y-2">
        <h1 className="text-4xl font-bold tracking-tight">campetto</h1>
        <p className="text-muted-foreground">
          Organizza le partite di calcetto con i tuoi amici.
        </p>
      </div>
      <Button size="lg">Inizia</Button>
      <ApiStatus />
    </section>
  );
}
