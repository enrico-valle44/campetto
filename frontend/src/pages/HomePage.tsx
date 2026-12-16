import { Button } from "@/components/ui/button";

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
    </section>
  );
}
