import { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  TextField,
  Typography,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { fetchBuyer, createBuyer, updateBuyer } from '../api/onecmock';
import type { Buyer } from '../api/onecmock';

export default function BuyerDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const isNew = id === 'new';

  const [buyer, setBuyer] = useState<Buyer | null>(null);
  const [loading, setLoading] = useState(!isNew);
  const [saving, setSaving] = useState(false);
  const [name, setName] = useState('');
  const [phone, setPhone] = useState('');
  const [email, setEmail] = useState('');
  const [address, setAddress] = useState('');
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    if (!id || isNew) return;
    setLoading(true);
    try {
      const data = await fetchBuyer(id);
      setBuyer(data);
      setName(data.Name);
      setPhone(data.Phone || '');
      setEmail(data.Email || '');
      setAddress(data.Address || '');
    } catch {
      /* ignore */
    } finally {
      setLoading(false);
    }
  }, [id, isNew]);

  useEffect(() => {
    load();
  }, [load]);

  const handleSave = async () => {
    if (!name.trim()) {
      setError('Название обязательно');
      return;
    }
    setError('');
    setSaving(true);
    try {
      const data = {
        Name: name.trim(),
        Phone: phone.trim() || null,
        Email: email.trim() || null,
        Address: address.trim() || null,
      };
      if (isNew) {
        await createBuyer(data);
        navigate('/buyers');
      } else if (id) {
        await updateBuyer(id, data);
        navigate('/buyers');
      }
    } catch {
      setError('Ошибка сохранения');
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <CircularProgress />;
  if (!isNew && !buyer) return <Typography>Покупатель не найден.</Typography>;

  return (
    <Box>
      <Button startIcon={<ArrowBackIcon />} onClick={() => navigate('/buyers')} sx={{ mb: 2 }}>
        Назад к покупателям
      </Button>

      <Typography variant="h5" sx={{ mb: 3 }}>
        {isNew ? 'Новый покупатель' : `Редактирование: ${buyer?.Name}`}
      </Typography>

      <Card>
        <CardContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, maxWidth: 500 }}>
            {!isNew && (
              <TextField
                label="ID"
                value={buyer?.Id || ''}
                disabled
                size="small"
              />
            )}
            <TextField
              label="Название"
              value={name}
              onChange={(e) => { setName(e.target.value); setError(''); }}
              required
              size="small"
              error={!!error && !name.trim()}
              helperText={error && !name.trim() ? error : undefined}
            />
            <TextField
              label="Телефон"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              size="small"
            />
            <TextField
              label="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              size="small"
            />
            <TextField
              label="Адрес"
              value={address}
              onChange={(e) => setAddress(e.target.value)}
              size="small"
              multiline
              rows={2}
            />

            {error && name.trim() && (
              <Typography color="error" variant="body2">{error}</Typography>
            )}

            <Box>
              <Button variant="contained" onClick={handleSave} disabled={saving}>
                {saving ? 'Сохранение…' : (isNew ? 'Создать' : 'Сохранить')}
              </Button>
            </Box>
          </Box>
        </CardContent>
      </Card>
    </Box>
  );
}
