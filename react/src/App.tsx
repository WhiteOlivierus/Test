import React, { useState } from "react";
import "./App.css";
import { Client, CreateFileRequest } from "./client";

const api = new Client("http://localhost:5166");

export default function App() {
  const [file, setFile] = useState<File | null>(null);
  const [result, setResult] = useState<unknown>(null);

  const onChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFile(e.target.files?.[0] ?? null);
  };

  const onSubmit = async (e: React.SubmitEvent) => {
    e.preventDefault();
    if (!file) return;
    const req = new CreateFileRequest({ file });
    const res = await api.postFile(req);
    setResult(res);
  };

  return (
    <div className="App" style={{ padding: 16 }}>
      <form onSubmit={onSubmit}>
        <input type="file" onChange={onChange} />
        <button type="submit" disabled={!file} style={{ marginLeft: 8 }}>
          Upload
        </button>
      </form>

      {result !== null && (
        <pre style={{ marginTop: 12, whiteSpace: "pre-wrap" }}>
          {typeof result === "string" ? result : JSON.stringify(result, null, 2)}
        </pre>
      )}
    </div>
  );
}
