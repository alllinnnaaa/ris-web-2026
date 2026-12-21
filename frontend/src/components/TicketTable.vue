
<script setup>
import { ref, onMounted } from 'vue'
import { statusLabels } from '../ticketsStore'
import {
  getEngineers,
  assignAssignee,
  changeTicketStatus,
  describeError
} from '../api/tickets'

const props = defineProps({
  items: { type: Array, required: true },
  role: { type: String, required: true },
  userId: { type: Number, required: true }
})

const emit = defineEmits(['updated'])

const engineers = ref([])
const selectedEngineers = ref({})
const busyId = ref(null)
const errorText = ref('')
const successText = ref('')

onMounted(async () => {
  if (props.role !== 'dispatcher') return

  try {
    engineers.value = await getEngineers()
  } catch (error) {
    errorText.value = describeError(error)
  }
})

async function assign(item) {
  if (item.assigneeUserId != null) {
    errorText.value = 'У этой заявки уже назначен исполнитель.'
    return
  }

  const engineerId = Number(selectedEngineers.value[item.id])

  if (!engineerId) {
    errorText.value = 'Выберите инженера'
    return
  }

  busyId.value = item.id
  errorText.value = ''
  successText.value = ''

  try {
    await assignAssignee(item.id, engineerId)
    successText.value = `Исполнитель назначен для заявки ${item.number}`
    delete selectedEngineers.value[item.id]
    emit('updated')
  } catch (error) {
    errorText.value = describeError(error)
  } finally {
    busyId.value = null
  }
}

async function startWork(item) {
  busyId.value = item.id
  errorText.value = ''
  successText.value = ''

  try {
    await changeTicketStatus(item.id, 'InProgress')
    successText.value = `Заявка ${item.number} переведена в работу`
    emit('updated')
  } catch (error) {
    errorText.value = describeError(error)
  } finally {
    busyId.value = null
  }
}
</script>

<template>
  <div>
    <p v-if="errorText" class="notice notice-error">
      {{ errorText }}
    </p>

    <p v-if="successText" class="notice">
      {{ successText }}
    </p>

    <div class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Тема</th>
            <th>Описание</th>
            <th>Счётчик</th>
            <th>Статус</th>
            <th v-if="role === 'dispatcher'">Исполнитель</th>
            <th>Действия</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="item in items" :key="item.id">
            <td>{{ item.number }}</td>

            <td>{{ item.title }}</td>

            <td class="description-cell">
              {{ item.description }}
            </td>

            <td>{{ item.meterId }}</td>

            <td>
              <span class="badge" :class="'st-' + item.status">
                {{ statusLabels[item.status] || item.status }}
              </span>
            </td>

            <td v-if="role === 'dispatcher'">
              <span v-if="item.assigneeUserId != null">
                {{ item.assigneeName || 'Исполнитель назначен' }}
              </span>

              <span v-else class="unassigned">
                Не назначен
              </span>
            </td>

            <td>
              <div
                v-if="
                  role === 'dispatcher' &&
                  item.assigneeUserId == null
                "
                class="actions"
              >
                <select
                  v-model="selectedEngineers[item.id]"
                  :disabled="
                    busyId === item.id ||
                    engineers.length === 0
                  "
                >
                  <option value="">Выберите инженера</option>

                  <option
                    v-for="engineer in engineers"
                    :key="engineer.id"
                    :value="engineer.id"
                  >
                    {{ engineer.fullName }}
                  </option>
                </select>

                <button
                  type="button"
                  class="primary"
                  :disabled="
                    busyId === item.id ||
                    engineers.length === 0
                  "
                  @click="assign(item)"
                >
                  {{ busyId === item.id ? 'Сохранение…' : 'Назначить' }}
                </button>
              </div>

              <span
                v-else-if="role === 'dispatcher'"
                class="assigned-label"
              >
                Назначено
              </span>

              <button
                v-else-if="
                  role === 'engineer' &&
                  item.assigneeUserId === userId &&
                  item.status === 'New'
                "
                type="button"
                class="primary"
                :disabled="busyId === item.id"
                @click="startWork(item)"
              >
                {{ busyId === item.id ? 'Сохранение…' : 'Взять в работу' }}
              </button>

              <span
                v-else-if="
                  role === 'engineer' &&
                  item.assigneeUserId === userId &&
                  item.status === 'InProgress'
                "
              >
                В работе
              </span>

              <span v-else>—</span>
            </td>
          </tr>

          <tr v-if="items.length === 0">
            <td :colspan="role === 'dispatcher' ? 7 : 6">
              Заявок пока нет.
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
