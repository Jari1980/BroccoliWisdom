import { useCallback, useEffect, useState } from "react";
import { getCurrentWisdom, getNextWisdom, type Wisdom } from "./api/wisdomApi";
import { Sprout, RefreshCw, Clock, Leaf, Heart, Activity } from "lucide-react";
import "./App.css";

const REFRESH_INTERVAL = 60_000;

function App() {
  const [wisdom, setWisdom] = useState<Wisdom | null>(null);
  const [countdown, setCountdown] = useState(60);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [refreshing, setRefreshing] = useState(false);

  const fetchWisdom = useCallback(async () => {
    try {
      const data = await getCurrentWisdom();
      setWisdom(data);
      setError(null);
    } catch {
      setError("Could not connect to Broccoli API");
    } finally {
      setLoading(false);
    }
  }, []);

  const handleNextWisdom = async () => {
    setRefreshing(true);

    try {
      const data = await getNextWisdom();
      setWisdom(data);
      setError(null);
    } catch {
      setError("Could not generate new broccoli wisdom");
    } finally {
      setRefreshing(false);
    }
  };

  useEffect(() => {
    fetchWisdom();
  }, [fetchWisdom]);

  useEffect(() => {
    const updateCountdown = () => {
      if (!wisdom) return;

      const updatedAt = new Date(wisdom.updatedAt).getTime();
      const nextUpdate = updatedAt + REFRESH_INTERVAL;
      const remaining = Math.max(0, nextUpdate - Date.now());

      setCountdown(Math.ceil(remaining / 1000));
    };

    updateCountdown();

    const timer = setInterval(updateCountdown, 250);

    return () => clearInterval(timer);
  }, [wisdom]);

  useEffect(() => {
    if (!wisdom) return;

    const updatedAt = new Date(wisdom.updatedAt).getTime();
    const nextUpdate = updatedAt + REFRESH_INTERVAL;
    const delay = Math.max(0, nextUpdate - Date.now());

    const timer = setTimeout(fetchWisdom, delay);

    return () => clearTimeout(timer);
  }, [wisdom, fetchWisdom]);

  const minutes = Math.floor(countdown / 60);
  const seconds = countdown % 60;

  return (
    <main className="dashboard">
      <header className="header">
        <div className="brand">
          <div className="brand-icon">
            <Sprout size={28} />
          </div>
          <span>
            Broccoli<span className="brand-light">Wisdom</span>
          </span>
        </div>

        <div className="live-status">
          <span className="status-dot" />
          SYSTEM ONLINE
        </div>
      </header>

      <section className="hero">
        <div className="hero-label">
          <Leaf size={16} />
          DAILY DOSE OF WISDOM
        </div>

        <div className="broccoli-illustration">🥦</div>

        <h1>
          A little wisdom.
          <br />
          <span>A lot of broccoli.</span>
        </h1>

        <p className="subtitle">
          Fresh thoughts, delivered every single minute.
        </p>
      </section>

      <section className="wisdom-card">
        <div className="card-top">
          <span className="card-label">
            <Sprout size={16} />
            BROCCOLI WISDOM #{wisdom?.id ?? "--"}
          </span>

          <Heart size={20} className="heart-icon" />
        </div>

        <div className="wisdom-content">
          {loading ? (
            <p className="wisdom-text">Growing wisdom...</p>
          ) : error ? (
            <p className="wisdom-error">{error}</p>
          ) : (
            <p className="wisdom-text">"{wisdom?.text}"</p>
          )}
        </div>

        <div className="card-footer">
          <span>
            <Clock size={15} />
            {wisdom
              ? new Date(wisdom.updatedAt).toLocaleTimeString()
              : "--:--:--"}
          </span>

          <span>FRESHLY GROWN</span>
        </div>
      </section>

      <button
        className="refresh-button"
        onClick={handleNextWisdom}
        disabled={refreshing}
      >
        <RefreshCw size={18} className={refreshing ? "spinning" : ""} />
        {refreshing ? "Growing wisdom..." : "Get new wisdom"}
      </button>

      <section className="stats">
        <div className="stat-card">
          <Activity size={20} />
          <div>
            <span className="stat-label">NEXT UPDATE</span>
            <strong>
              {minutes}:{String(seconds).padStart(2, "0")}
            </strong>
          </div>
        </div>

        <div className="stat-card">
          <RefreshCw size={20} />
          <div>
            <span className="stat-label">REFRESH RATE</span>
            <strong>60 seconds</strong>
          </div>
        </div>
      </section>

      <footer>
        <p>
          Made with <Heart size={13} /> and lots of broccoli.
        </p>
        <span>GROW YOUR MIND. EAT YOUR GREENS.</span>
      </footer>
    </main>
  );
}

export default App;
