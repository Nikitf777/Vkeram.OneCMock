import { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  Typography,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { fetchBill, updateBillStatus } from '../api/onecmock';
import type { BillStatus } from '../api/onecmock';

const paymentStatuses = ['Не оплачен', 'Частично оплачен', 'Оплачен'];
const shipmentStatuses = ['Не отгружен', 'Частично отгружен', 'Отгружен'];

const paymentColor: Record<string, 'success' | 'warning' | 'info' | 'default'> = {
  'Оплачен': 'success',
  'Частично оплачен': 'info',
  'Не оплачен': 'warning',
};

const shipmentColor: Record<string, 'success' | 'warning' | 'info' | 'default'> = {
  'Отгружен': 'success',
  'Частично отгружен': 'info',
  'Не отгружен': 'warning',
};

export default function BillDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [bill, setBill] = useState<BillStatus | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [paymentStatus, setPaymentStatus] = useState('');
  const [shipmentStatus, setShipmentStatus] = useState('');

  const load = useCallback(async () => {
    if (!id) return;
    setLoading(true);
    try {
      const data = await fetchBill(id);
      setBill(data);
      setPaymentStatus(data.PaymentStatus);
      setShipmentStatus(data.ShipmentStatus);
    } catch {
      /* ignore */
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    load();
  }, [load]);

  const handleSave = async () => {
    if (!id) return;
    setSaving(true);
    try {
      await updateBillStatus(id, paymentStatus, shipmentStatus);
      await load();
    } catch {
      /* ignore */
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <CircularProgress />;
  if (!bill) return <Typography>Счёт не найден.</Typography>;

  return (
    <Box>
      <Button startIcon={<ArrowBackIcon />} onClick={() => navigate('/bills')} sx={{ mb: 2 }}>
        Назад к счетам
      </Button>

      <Typography variant="h5" sx={{ mb: 3 }}>Счёт {bill.Id}</Typography>

      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography variant="caption" color="text.secondary">ID счёта</Typography>
          <Typography sx={{ fontFamily: 'monospace', mb: 1 }}>{bill.Id}</Typography>
          <Typography variant="caption" color="text.secondary">Покупатель</Typography>
          <Typography sx={{ mb: 1 }}>{bill.Buyer} (ID: {bill.BuyerId})</Typography>
        </CardContent>
      </Card>

      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography variant="h6" sx={{ mb: 2 }}>Статусы</Typography>
          <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 2, mb: 2 }}>
            <FormControl size="small" sx={{ minWidth: 220 }}>
              <InputLabel>Статус оплаты</InputLabel>
              <Select
                value={paymentStatus}
                label="Статус оплаты"
                onChange={(e) => setPaymentStatus(e.target.value)}
              >
                {paymentStatuses.map((s) => (
                  <MenuItem key={s} value={s}>{s}</MenuItem>
                ))}
              </Select>
            </FormControl>
            <FormControl size="small" sx={{ minWidth: 220 }}>
              <InputLabel>Статус отгрузки</InputLabel>
              <Select
                value={shipmentStatus}
                label="Статус отгрузки"
                onChange={(e) => setShipmentStatus(e.target.value)}
              >
                {shipmentStatuses.map((s) => (
                  <MenuItem key={s} value={s}>{s}</MenuItem>
                ))}
              </Select>
            </FormControl>
          </Box>

          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
            <Typography variant="body2" color="text.secondary">Текущие:</Typography>
            <Chip size="small" label={bill.PaymentStatus} color={paymentColor[bill.PaymentStatus] || 'default'} />
            <Chip size="small" label={bill.ShipmentStatus} color={shipmentColor[bill.ShipmentStatus] || 'default'} />
          </Box>

          <Button
            variant="contained"
            onClick={handleSave}
            disabled={saving || (paymentStatus === bill.PaymentStatus && shipmentStatus === bill.ShipmentStatus)}
            sx={{ mt: 2 }}
          >
            {saving ? 'Сохранение…' : 'Сохранить'}
          </Button>
        </CardContent>
      </Card>
    </Box>
  );
}
