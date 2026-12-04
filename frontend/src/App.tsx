import { useEffect, useMemo, useState, type FormEvent } from 'react'
import { ArrowDownUp, ArrowUpRight, CarFront, Check, ChevronDown, CircleHelp, Filter, Gauge, LayoutGrid, List, LoaderCircle, MoreHorizontal, Plus, Search, Settings2, SlidersHorizontal, X } from 'lucide-react'
import { vehiclesApi } from './api'
import type { Vehicle, VehicleInput, VehicleStatus } from './types'
import './App.css'

const emptyVehicle: VehicleInput = {
  make: '', model: '', trim: '', year: new Date().getFullYear(), bodyStyle: 'SUV',
  fuelType: 'Gasoline', mileage: 0, price: 0, status: 'Available', imageUrl: '',
}
const statuses: Array<'All vehicles' | VehicleStatus> = ['All vehicles', 'Available', 'Reserved', 'Sold']
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 })
const number = new Intl.NumberFormat('en-US')
const today = new Intl.DateTimeFormat('en-US', { weekday: 'long', month: 'long', day: '2-digit' }).format(new Date()).toUpperCase()

function App() {
  const [vehicles, setVehicles] = useState<Vehicle[]>([])
  const [query, setQuery] = useState('')
  const [activeStatus, setActiveStatus] = useState<(typeof statuses)[number]>('All vehicles')
  const [editing, setEditing] = useState<Vehicle | null>(null)
  const [formOpen, setFormOpen] = useState(false)
  const [form, setForm] = useState<VehicleInput>(emptyVehicle)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')

  async function refresh() {
    try {
      setVehicles(await vehiclesApi.list())
      setError('')
    }
    catch (requestError) { setError(requestError instanceof Error ? requestError.message : 'Could not load vehicles.') }
    finally { setLoading(false) }
  }

  useEffect(() => { void refresh() }, [])
  const filteredVehicles = useMemo(() => vehicles.filter((vehicle) => {
    const matchesStatus = activeStatus === 'All vehicles' || vehicle.status === activeStatus
    const searchable = `${vehicle.year} ${vehicle.make} ${vehicle.model} ${vehicle.trim} ${vehicle.bodyStyle}`.toLowerCase()
    return matchesStatus && searchable.includes(query.toLowerCase().trim())
  }), [vehicles, activeStatus, query])
  const availableCount = vehicles.filter((vehicle) => vehicle.status === 'Available').length
  const inventoryValue = vehicles.filter((vehicle) => vehicle.status !== 'Sold').reduce((total, vehicle) => total + vehicle.price, 0)

  function openCreate() {
    setEditing(null); setForm(emptyVehicle); setFormOpen(true)
  }
  function openEdit(vehicle: Vehicle) {
    setEditing(vehicle)
    setForm({ make: vehicle.make, model: vehicle.model, trim: vehicle.trim, year: vehicle.year,
      bodyStyle: vehicle.bodyStyle, fuelType: vehicle.fuelType, mileage: vehicle.mileage,
      price: vehicle.price, status: vehicle.status, imageUrl: vehicle.imageUrl })
    setFormOpen(true)
  }
  async function saveVehicle(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setSaving(true); setError('')
    try {
      if (editing) await vehiclesApi.update(editing.id, form)
      else await vehiclesApi.create(form)
      setFormOpen(false); await refresh()
    } catch (requestError) { setError(requestError instanceof Error ? requestError.message : 'Could not save vehicle.') }
    finally { setSaving(false) }
  }
  async function deleteVehicle(vehicle: Vehicle) {
    if (!window.confirm(`Remove ${vehicle.year} ${vehicle.make} ${vehicle.model} from inventory?`)) return
    try { await vehiclesApi.delete(vehicle.id); await refresh() }
    catch (requestError) { setError(requestError instanceof Error ? requestError.message : 'Could not delete vehicle.') }
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <a className="brand" href="#inventory" aria-label="The Best Vehicles home"><span className="brand-mark"><CarFront size={21} strokeWidth={2.2} /></span><span className="brand-name">MOTOR<span>HOUSE</span></span></a>
        <div className="side-label">WORKSPACE</div>
        <nav className="side-nav" aria-label="Main navigation">
          <a className="nav-item active" href="#inventory"><LayoutGrid size={18} /><span>Inventory</span><span className="nav-count">{vehicles.length}</span></a>
          <a className="nav-item" href="#inventory"><Gauge size={18} /><span>Performance</span></a>
          <a className="nav-item" href="#inventory"><Settings2 size={18} /><span>Settings</span></a>
        </nav>
        <div className="sidebar-bottom">
          <div className="api-status"><span className="status-light" /><div><strong>API connected</strong><small>Vehicles service</small></div><ArrowUpRight size={15} /></div>
          <button className="profile" type="button"><span className="avatar">JM</span><span className="profile-copy"><strong>Jordan Miller</strong><small>Store manager</small></span><MoreHorizontal size={19} /></button>
        </div>
      </aside>
      <main className="main-content" id="inventory">
        <header className="topbar"><div className="breadcrumb">Workspace <span>/</span> <strong>Inventory</strong></div><div className="topbar-actions"><button className="icon-button" title="Help" aria-label="Help"><CircleHelp size={18} /></button><span className="topbar-divider" /><span className="today-label">{today}</span></div></header>
        <section className="page-content">
          <div className="page-heading"><div><div className="eyebrow">VEHICLE OPERATIONS <span className="eyebrow-line" /></div><h1>Inventory</h1><p className="heading-subtitle">Manage your vehicles, pricing, and availability.</p></div><button className="primary-button" onClick={openCreate}><Plus size={17} /> Add vehicle</button></div>
          <div className="summary-row">
            <div className="summary-item"><span className="summary-label">TOTAL VEHICLES</span><strong>{vehicles.length.toString().padStart(2, '0')}</strong><span className="summary-note">Across all statuses</span></div>
            <div className="summary-item"><span className="summary-label">AVAILABLE NOW</span><strong>{availableCount.toString().padStart(2, '0')}</strong><span className="summary-note"><span className="summary-dot" /> Ready for sale</span></div>
            <div className="summary-item"><span className="summary-label">ACTIVE INVENTORY VALUE</span><strong>{money.format(inventoryValue)}</strong><span className="summary-note">Excludes sold vehicles</span></div>
            <div className="summary-aside"><span className="summary-aside-icon"><ArrowDownUp size={16} /></span><span>Inventory updates<br />in real time</span></div>
          </div>
          <div className="inventory-toolbar"><div className="tabs" role="tablist" aria-label="Filter by vehicle status">{statuses.map((status) => <button key={status} role="tab" aria-selected={activeStatus === status} className={`tab ${activeStatus === status ? 'selected' : ''}`} onClick={() => setActiveStatus(status)}>{status}<span className="tab-count">{status === 'All vehicles' ? vehicles.length : vehicles.filter((vehicle) => vehicle.status === status).length}</span></button>)}</div><div className="toolbar-controls"><label className="search-box"><Search size={16} /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search inventory" /></label><button className="filter-button" type="button" title="Filter inventory"><SlidersHorizontal size={16} /><span>Filter</span><span className="filter-number">0</span></button><button className="view-toggle" type="button" title="List view" aria-label="List view"><List size={17} /></button></div></div>
          {error && <div className="error-banner" role="alert"><span>{error}</span><button onClick={() => void refresh()} type="button">Retry</button></div>}
          <div className="table-wrap"><table className="vehicle-table"><thead><tr><th><input type="checkbox" aria-label="Select all vehicles" /></th><th>VEHICLE</th><th>STATUS</th><th>YEAR</th><th>MILEAGE</th><th>FUEL</th><th>PRICE</th><th><span className="sr-only">Actions</span></th></tr></thead><tbody>
            {loading ? <tr><td className="empty-cell" colSpan={8}><LoaderCircle className="spinner" size={21} /> Loading inventory</td></tr> : filteredVehicles.length === 0 ? <tr><td className="empty-cell" colSpan={8}>No vehicles match this view.</td></tr> : filteredVehicles.map((vehicle) => <tr key={vehicle.id}>
              <td><input type="checkbox" aria-label={`Select ${vehicle.make} ${vehicle.model}`} /></td>
              <td><div className="vehicle-cell"><img src={vehicle.imageUrl} alt={`${vehicle.make} ${vehicle.model}`} /><div className="vehicle-name"><strong>{vehicle.make} {vehicle.model}</strong><span>{vehicle.trim} <span className="vehicle-divider">·</span> {vehicle.bodyStyle}</span></div></div></td>
              <td><span className={`status-pill status-${vehicle.status.toLowerCase()}`}><span />{vehicle.status}</span></td><td className="muted-cell">{vehicle.year}</td><td className="muted-cell">{number.format(vehicle.mileage)} mi</td><td className="muted-cell">{vehicle.fuelType}</td><td className="price-cell">{money.format(vehicle.price)}</td>
              <td><div className="row-actions"><button className="row-action" title="Edit vehicle" aria-label={`Edit ${vehicle.make} ${vehicle.model}`} onClick={() => openEdit(vehicle)}><Settings2 size={16} /></button><button className="row-action" title="Remove vehicle" aria-label={`Remove ${vehicle.make} ${vehicle.model}`} onClick={() => void deleteVehicle(vehicle)}><X size={16} /></button></div></td>
            </tr>)}
          </tbody></table></div>
          <footer className="table-footer"><span>Showing <strong>{filteredVehicles.length}</strong> of <strong>{vehicles.length}</strong> vehicles</span><button className="footer-link" type="button"><Filter size={14} /> Updated just now <ChevronDown size={14} /></button></footer>
        </section>
      </main>
      {formOpen && <div className="modal-backdrop" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) setFormOpen(false) }}><section className="vehicle-modal" role="dialog" aria-modal="true" aria-labelledby="form-title"><header className="modal-header"><div><span className="eyebrow">INVENTORY DETAILS</span><h2 id="form-title">{editing ? 'Edit vehicle' : 'Add vehicle'}</h2></div><button className="icon-button" onClick={() => setFormOpen(false)} aria-label="Close dialog"><X size={18} /></button></header>
        <form onSubmit={saveVehicle}><div className="form-grid">
          <label>Make<input required maxLength={60} value={form.make} onChange={(event) => setForm({ ...form, make: event.target.value })} /></label><label>Model<input required maxLength={60} value={form.model} onChange={(event) => setForm({ ...form, model: event.target.value })} /></label>
          <label>Trim<input required maxLength={60} value={form.trim} onChange={(event) => setForm({ ...form, trim: event.target.value })} /></label><label>Year<input type="number" required min={1950} max={2100} value={form.year} onChange={(event) => setForm({ ...form, year: Number(event.target.value) })} /></label>
          <label>Body style<select value={form.bodyStyle} onChange={(event) => setForm({ ...form, bodyStyle: event.target.value })}>{['SUV', 'Sedan', 'Coupe', 'Wagon', 'Truck', 'Convertible'].map((value) => <option key={value}>{value}</option>)}</select></label>
          <label>Fuel type<select value={form.fuelType} onChange={(event) => setForm({ ...form, fuelType: event.target.value })}>{['Gasoline', 'Diesel', 'Electric', 'Hybrid'].map((value) => <option key={value}>{value}</option>)}</select></label>
          <label>Mileage<input type="number" required min={0} value={form.mileage} onChange={(event) => setForm({ ...form, mileage: Number(event.target.value) })} /></label><label>Price (USD)<input type="number" required min={0.01} step="0.01" value={form.price || ''} onChange={(event) => setForm({ ...form, price: Number(event.target.value) })} /></label>
          <label>Status<select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value as VehicleStatus })}>{(['Available', 'Reserved', 'Sold'] as VehicleStatus[]).map((value) => <option key={value}>{value}</option>)}</select></label>
          <label className="field-wide">Image URL<input type="url" required value={form.imageUrl} onChange={(event) => setForm({ ...form, imageUrl: event.target.value })} placeholder="https://example.com/vehicle.jpg" /></label>
        </div><div className="modal-footer"><button type="button" className="secondary-button" onClick={() => setFormOpen(false)}>Cancel</button><button className="primary-button" type="submit" disabled={saving}>{saving ? <LoaderCircle className="spinner" size={16} /> : <Check size={16} />}{editing ? 'Save changes' : 'Add to inventory'}</button></div></form>
      </section></div>}
    </div>
  )
}

export default App
