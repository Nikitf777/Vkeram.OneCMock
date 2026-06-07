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
import { fetchProduct, createProduct, updateProduct } from '../api/onecmock';
import type { Product } from '../api/onecmock';

export default function ProductDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const isNew = id === 'new';

  const [product, setProduct] = useState<Product | null>(null);
  const [loading, setLoading] = useState(!isNew);
  const [saving, setSaving] = useState(false);
  const [name, setName] = useState('');
  const [vat, setVat] = useState('20%');
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    if (!id || isNew) return;
    setLoading(true);
    try {
      const data = await fetchProduct(id);
      setProduct(data);
      setName(data.Name);
      setVat(data.Vat);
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
      if (isNew) {
        await createProduct({ Name: name.trim(), Vat: vat.trim() || null });
        navigate('/products');
      } else if (id) {
        await updateProduct(id, { Name: name.trim(), Vat: vat.trim() || null });
        navigate('/products');
      }
    } catch {
      setError('Ошибка сохранения');
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <CircularProgress />;
  if (!isNew && !product) return <Typography>Товар не найден.</Typography>;

  return (
    <Box>
      <Button startIcon={<ArrowBackIcon />} onClick={() => navigate('/products')} sx={{ mb: 2 }}>
        Назад к товарам
      </Button>

      <Typography variant="h5" sx={{ mb: 3 }}>
        {isNew ? 'Новый товар' : `Редактирование: ${product?.Name}`}
      </Typography>

      <Card>
        <CardContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, maxWidth: 500 }}>
            {!isNew && (
              <TextField
                label="ID"
                value={product?.Id || ''}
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
              label="НДС"
              value={vat}
              onChange={(e) => setVat(e.target.value)}
              size="small"
              placeholder="20%"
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
