<template>
    <section class="transaction-history">
        <h2 class="transaction-history__title">Transaction history</h2>

        <v-progress-linear v-if="loading" indeterminate color="primary" />

        <p v-else-if="sortedTransactions.length === 0" class="transaction-history__empty">No transactions yet.</p>

        <table v-else class="transaction-history__table">
            <thead>
                <tr>
                    <th class="transaction-history__cell">Date</th>
                    <th class="transaction-history__cell">Description</th>
                    <th class="transaction-history__cell transaction-history__cell--amount">Amount</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="transaction in sortedTransactions" :key="transaction.id" class="transaction-history__row">
                    <td class="transaction-history__cell transaction-history__cell--muted">
                        {{ formatDate(transaction.createdAt) }}
                    </td>
                    <td class="transaction-history__cell">
                        <strong>{{ transaction.description }}</strong>
                        <div class="transaction-history__type">{{ transaction.transactionType.type }}</div>
                    </td>
                    <td
                        class="transaction-history__cell transaction-history__cell--amount"
                        :class="transaction.amount > 0 ? 'transaction-history__cell--positive' : 'transaction-history__cell--muted'"
                    >
                        {{ formatAmount(transaction.amount) }}
                    </td>
                </tr>
            </tbody>
        </table>
    </section>
</template>

<script setup lang="ts">
import type { Transaction } from '@models';
import { computed } from 'vue';

const props = defineProps<{
    transactions: Transaction[];
    loading: boolean;
}>();

// Newest first
const sortedTransactions = computed(() => [...props.transactions].sort((a, b) => b.id - a.id));

function formatDate(value: string | null) {
    if (!value) {
        return '';
    }

    return new Date(value).toLocaleString('en-US', {
        month: 'short',
        day: 'numeric',
        hour: 'numeric',
        minute: '2-digit',
    });
}

function formatAmount(amount: number) {
    const text = Math.abs(amount).toLocaleString('en-US', { style: 'currency', currency: 'USD' });

    return amount > 0 ? `+${text}` : `-${text}`;
}
</script>

<style scoped lang="scss">
.transaction-history {
    padding: 1.6rem;
    background: white;
    border: 0.1rem solid var(--atm-color-border);
    border-radius: var(--atm-radius);

    &__title {
        margin: 0 0 1.6rem;
        font-size: 1.8rem;
    }

    &__empty {
        color: var(--atm-color-muted);
        text-align: center;
    }

    &__table {
        width: 100%;
        border-collapse: collapse;
    }

    &__row {
        border-top: 0.1rem solid var(--atm-color-border);
    }

    &__cell {
        padding: 1.2rem 0.4rem;
        font-size: 1.4rem;
        text-align: left;
        vertical-align: top;

        &--amount {
            text-align: right;
            white-space: nowrap;
        }

        &--muted {
            color: var(--atm-color-muted);
        }

        &--positive {
            font-weight: 600;
            color: var(--atm-color-primary);
        }
    }

    &__type {
        font-size: 1.2rem;
        color: var(--atm-color-muted);
    }

    @media (min-width: 960px) {
        padding: 2.4rem;
    }
}
</style>
