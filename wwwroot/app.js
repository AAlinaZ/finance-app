const API = '/api';

let chart = null;
let editingId = null; // здесь храним id, если редактируем

document.getElementById('date').valueAsDate = new Date();

// отправка формы (и добавление, и сохранение)
document.getElementById('transactionForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const data = {
        amount: parseFloat(document.getElementById('amount').value),
        date: document.getElementById('date').value,
        type: document.getElementById('type').value,
        category: document.getElementById('category').value.trim(),
        comment: document.getElementById('comment').value.trim() || null
    };

    let res;

    if (editingId) {
        // если редактируем
        data.id = editingId;
        res = await fetch(`${API}/transactions/${editingId}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
    } else {
        // если добавляем новую
        res = await fetch(`${API}/transactions`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
    }

    if (res.ok) {
        resetForm();
        await loadData();
    } else {
        alert('Ошибка. Проверьте, что все поля заполнены правильно');
    }
});

// кнопка отмены редактирования
document.getElementById('cancelEditBtn').addEventListener('click', resetForm);

function resetForm() {
    editingId = null;
    document.getElementById('editId').value = '';
    document.getElementById('transactionForm').reset();
    document.getElementById('date').valueAsDate = new Date();
    document.getElementById('submitBtn').textContent = 'Добавить';
    document.getElementById('cancelEditBtn').style.display = 'none';
}

// фильтры
document.getElementById('applyFilters').addEventListener('click', loadData);

document.getElementById('resetFilters').addEventListener('click', () => {
    document.getElementById('filterFrom').value = '';
    document.getElementById('filterTo').value = '';
    document.getElementById('filterType').value = '';
    document.getElementById('filterCategory').value = '';
    loadData();
});

// загрузка списка и итогов
async function loadData() {
    const from = document.getElementById('filterFrom').value;
    const to = document.getElementById('filterTo').value;
    const type = document.getElementById('filterType').value;
    const category = document.getElementById('filterCategory').value;

    const params = new URLSearchParams();
    if (from) params.append('from', from);
    if (to) params.append('to', to);
    if (type) params.append('type', type);
    if (category) params.append('category', category);

    // получаем операции
    const listRes = await fetch(`${API}/transactions?${params}`);
    const transactions = await listRes.json();

    const tbody = document.getElementById('transactionsBody');
    tbody.innerHTML = '';

    transactions.forEach(t => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
      <td>${t.date.slice(0, 10)}</td>
      <td>${t.type === 'Income' ? 'Доход' : 'Расход'}</td>
      <td>${t.category}</td>
      <td class="${t.type === 'Income' ? 'amount-income' : 'amount-expense'}">
        ${t.type === 'Income' ? '+' : '−'}${Number(t.amount).toFixed(2)}
      </td>
      <td>${t.comment || ''}</td>
      <td class="actions">
        <button onclick="startEdit(${t.id})" class="secondary">Изменить</button>
        <button onclick="deleteTransaction(${t.id})" class="delete">Удалить</button>
      </td>
    `;
        tbody.appendChild(tr);
    });

    // получаем итоги
    const summaryRes = await fetch(`${API}/reports/summary?${params}`);
    const summary = await summaryRes.json();

    document.getElementById('totalIncome').textContent = Number(summary.income).toFixed(2);
    document.getElementById('totalExpense').textContent = Number(summary.expense).toFixed(2);
    document.getElementById('balance').textContent = Number(summary.balance).toFixed(2);

    updateChart(summary.byCategory);
}

// начать редактирование
async function startEdit(id) {
    const res = await fetch(`${API}/transactions/${id}`);
    if (!res.ok) return;

    const t = await res.json();

    editingId = t.id;
    document.getElementById('editId').value = t.id;
    document.getElementById('amount').value = t.amount;
    document.getElementById('date').value = t.date.slice(0, 10);
    document.getElementById('type').value = t.type;
    document.getElementById('category').value = t.category;
    document.getElementById('comment').value = t.comment || '';

    document.getElementById('submitBtn').textContent = 'Сохранить';
    document.getElementById('cancelEditBtn').style.display = 'inline-block';

    // поднимаем страницу к форме
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

// удаление
async function deleteTransaction(id) {
    if (!confirm('Удалить операцию?')) return;

    const res = await fetch(`${API}/transactions/${id}`, {
        method: 'DELETE'
    });

    if (res.ok) {
        if (editingId === id) resetForm();
        await loadData();
    }
}

// диаграмма
function updateChart(data) {
    const ctx = document.getElementById('chart').getContext('2d');

    if (chart) chart.destroy();
    if (!data || data.length === 0) return;

    const total = data.reduce((sum, x) => sum + x.total, 0);

    chart = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: data.map(x => x.category),
            datasets: [{
                data: data.map(x => x.total),
                backgroundColor: [
                    '#36A7A2', '#229E99', '#72A85F', '#C1B225', '#F58606',
                    '#EF6803', '#E94900', '#C63333', '#DC4B4F', '#F2636A'
                ],
                borderWidth: 0
            }]
        },
        options: {
            plugins: {
                legend: {
                    position: 'right',
                    labels: {
                        color: '#c5ced0',
                        font: { size: 14 },
                        padding: 16,
                        boxWidth: 14
                    }
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const value = context.raw;
                            const percent = total > 0 ? ((value / total) * 100).toFixed(1) : 0;
                            return `${context.label}: ${value.toFixed(2)} ₽ (${percent}%)`;
                        }
                    }
                }
            }
        }
    });
}

// загружаем данные при открытии страницы
loadData();