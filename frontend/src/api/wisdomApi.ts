const API_URL = import.meta.env.VITE_API_URL;

export interface Wisdom {
  id: number;
  text: string;
  updatedAt: string;
}

export async function getCurrentWisdom(): Promise<Wisdom> {
  const response = await fetch(`${API_URL}/api/wisdom`);

  if (!response.ok) {
    throw new Error('Could not fetch broccoli wisdom');
  }

  return response.json();
}

export async function getNextWisdom(): Promise<Wisdom> {
  const response = await fetch(`${API_URL}/api/wisdom/next`, {
    method: 'POST',
  });

  if (!response.ok) {
    throw new Error('Could not generate new broccoli wisdom');
  }

  return response.json();
}