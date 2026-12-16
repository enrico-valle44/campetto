import { Routes, Route } from "react-router";
import { HomePage } from "@/pages/HomePage";
import { Layout } from "@/components/Layout";
import { NotFoundPage } from "@/pages/NotFoundPage";

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<HomePage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}
