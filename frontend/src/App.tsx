import { useEffect, useState } from 'react';
import axios from 'axios';
import { BarChart, Bar, CartesianGrid, PieChart, Pie, Cell, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';

type Dashboard = {
  всегоEP: number;
  общийПлан: number;
  общийФакт: number;
  cashflow: { месяц: number; поток: number }[];
  statusData: { статус: string; количество: number }[];
  topRisks: { кодЕР: string; название: string; вероятностьСрываСроков: number; вероятностьБлокировки: number; уровеньРиска: string; обоснование: string }[];
};

const colors = ['#4f46e5', '#ef4444', '#f59e0b', '#10b981', '#8b5cf6'];

export function App() {
  const [data, setData] = useState<Dashboard | null>(null);

  useEffect(() => {
    axios.get<Dashboard>('http://localhost:8080/api/ep/dashboard').then((r) => setData(r.data));
  }, []);

  if (!data) return <div className="loading">Загрузка ERP-дашборда...</div>;

  return (
    <main className="page">
      <header className="hero">
        <h1>ERP для девелопмента жилых комплексов</h1>
        <p>Production WBS • Fin WBS • Decision EP • AI-анализ рисков</p>
      </header>

      <section className="kpi-grid">
        <article className="card"><h3>Всего EP</h3><strong>{data.всегоEP}</strong></article>
        <article className="card"><h3>Плановый бюджет</h3><strong>{formatMoney(data.общийПлан)}</strong></article>
        <article className="card"><h3>Фактический бюджет</h3><strong>{formatMoney(data.общийФакт)}</strong></article>
      </section>

      <section className="charts">
        <article className="card chart-card">
          <h3>Влияние EP на денежный поток</h3>
          <ResponsiveContainer width="100%" height={280}>
            <BarChart data={data.cashflow}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="месяц" />
              <YAxis />
              <Tooltip />
              <Bar dataKey="поток" fill="#4f46e5" radius={8} />
            </BarChart>
          </ResponsiveContainer>
        </article>
        <article className="card chart-card">
          <h3>Статусы EP</h3>
          <ResponsiveContainer width="100%" height={280}>
            <PieChart>
              <Pie data={data.statusData} dataKey="количество" nameKey="статус" outerRadius={95}>
                {data.statusData.map((_, index) => <Cell key={index} fill={colors[index % colors.length]} />)}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </article>
      </section>

      <section className="card">
        <h3>AI-риск-радар по EP</h3>
        <table>
          <thead>
            <tr>
              <th>Код</th><th>EP</th><th>Риск сроков</th><th>Риск блокировки</th><th>Уровень</th><th>Комментарий</th>
            </tr>
          </thead>
          <tbody>
            {data.topRisks.map((r) => (
              <tr key={r.кодЕР}>
                <td>{r.кодЕР}</td>
                <td>{r.название}</td>
                <td>{Math.round(r.вероятностьСрываСроков * 100)}%</td>
                <td>{Math.round(r.вероятностьБлокировки * 100)}%</td>
                <td><span className={`risk ${r.уровеньРиска.toLowerCase()}`}>{r.уровеньРиска}</span></td>
                <td>{r.обоснование}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </main>
  );
}

function formatMoney(value: number) {
  return new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB', maximumFractionDigits: 0 }).format(value);
}
