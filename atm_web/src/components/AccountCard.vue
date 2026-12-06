<template>
    <button
        type="button"
        class="account-card"
        :class="{ 'account-card--selected': selected }"
        @click="emit('select', account.id)"
    >
        <span class="account-card__name">{{ account.name }}</span>
        <span class="account-card__label">Available balance</span>
        <span class="account-card__balance">
            {{ account.balance.toLocaleString('en-US', { style: 'currency', currency: 'USD' }) }}
        </span>
        <span v-if="selected" class="account-card__selected">Selected</span>
    </button>
</template>

<script setup lang="ts">
import type { Account } from '@models';

defineProps<{
    account: Account;
    selected: boolean;
}>();

const emit = defineEmits<{
    select: [accountId: number];
}>();
</script>

<style scoped lang="scss">
.account-card {
    display: flex;
    flex-direction: column;
    align-items: flex-start;
    padding: 1.2rem;
    font: inherit;
    text-align: left;
    cursor: pointer;
    background: white;
    border: 0.2rem solid var(--atm-color-border);
    border-radius: var(--atm-radius);

    &--selected {
        border-color: var(--atm-color-primary);
    }

    &__name {
        font-weight: 600;
    }

    &__label {
        font-size: 1.3rem;
        color: var(--atm-color-muted);
    }

    &__balance {
        margin-top: 0.4rem;
        font-size: 2rem;
        font-weight: 700;
    }

    &__selected {
        margin-top: 0.8rem;
        font-size: 1.2rem;
        font-weight: 600;
        color: var(--atm-color-primary);
    }

    @media (min-width: 600px) {
        padding: 1.6rem;

        &__balance {
            font-size: 2.8rem;
        }
    }
}
</style>
