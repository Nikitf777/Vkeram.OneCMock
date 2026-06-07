import { useState, useEffect, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Box,
  Button,
  Chip,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  IconButton,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { fetchBills, deleteBill } from '../api/onecmock';
import type { Bill } from '../api/onecmock';

const paymentColor: Record<string, 'success' | 'warning' | 'error' | 'info' | 'default'> = {
  'Оплачен': 'success',
  'Частично оплачен': 'info',
  'Не оплачен': 'warning',
};

const shipmentColor: Record<string, 'success' | 'warning' | 'error' | 'info' | 'default'> = {
  'Отгружен': 'success',
  'Частично отгружен': 'info',
  'Не отгружен': 'warning',
};

export default function BillsPage() {
  const navigate = useNavigate();
  const [bills, setBills] = useState<Bill[]>([]);
  const [loading, setLoading] = useState(true);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [deleting, setDeleting] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      setBills(await fetchBills());
    } catch {
      /* ignore */
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const handleDelete = async () => {
    if (!deleteId) return;
    setDeleting(true);
    try {
      await deleteBill(deleteId);
      await load();
    } catch {
      /* ignore */
    } finally {
      setDeleting(false);
      setDeleteId(null);
    }
  };

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h5">Счета покупателям</Typography>
      </Box>

      {loading ? (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
          <CircularProgress />
        </Box>
      ) : (
        <TableContainer component={Paper}>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>ID</TableCell>
                <TableCell>Покупатель</TableCell>
                <TableCell>Статус оплаты</TableCell>
                <TableCell>Статус отгрузки</TableCell>
                <TableCell align="right">Позиций</TableCell>
                <TableCell>Создан</TableCell>
                <TableCell align="right" sx={{ width: 60 }} />
              </TableRow>
            </TableHead>
            <TableBody>
              {bills.map((b) => (
                <TableRow
                  key={b.Id}
                  hover
                  sx={{ cursor: 'pointer' }}
                  onClick={() => navigate(`/bills/${encodeURIComponent(b.Id)}`)}
                >
                  <TableCell sx={{ fontFamily: 'monospace', maxWidth: 140, overflow: 'hidden', textOverflow: 'ellipsis' }}>
                    {b.Id}
                  </TableCell>
                  <TableCell>{b.Buyer}</TableCell>
                  <TableCell>
                    <Chip
                      size="small"
                      label={b.PaymentStatus}
                      color={paymentColor[b.PaymentStatus] || 'default'}
                    />
                  </TableCell>
                  <TableCell>
                    <Chip
                      size="small"
                      label={b.ShipmentStatus}
                      color={shipmentColor[b.ShipmentStatus] || 'default'}
                    />
                  </TableCell>
                  <TableCell align="right">{b.Items.length}</TableCell>
                  <TableCell>{new Date(b.CreatedAt).toLocaleString()}</TableCell>
                  <TableCell align="right">
                    <IconButton
                      size="small"
                      color="error"
                      onClick={(e) => {
                        e.stopPropagation();
                        setDeleteId(b.Id);
                      }}
                    >
                      <DeleteIcon fontSize="small" />
                    </IconButton>
                  </TableCell>
                </TableRow>
              ))}
              {bills.length === 0 && (
                <TableRow>
                  <TableCell colSpan={7} align="center">
                    <Typography color="text.secondary" sx={{ py: 2 }}>Нет счетов</Typography>
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      <Dialog open={!!deleteId} onClose={() => !deleting && setDeleteId(null)} maxWidth="xs" fullWidth>
        <DialogTitle>Удалить счёт</DialogTitle>
        <DialogContent>
          <DialogContentText>
            Вы уверены, что хотите удалить этот счёт?
          </DialogContentText>
          {deleteId && (
            <Typography variant="caption" color="text.secondary" sx={{ fontFamily: 'monospace' }}>
              {deleteId}
            </Typography>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteId(null)} disabled={deleting}>Отмена</Button>
          <Button variant="contained" color="error" onClick={handleDelete} disabled={deleting}>
            {deleting ? 'Удаление…' : 'Удалить'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
